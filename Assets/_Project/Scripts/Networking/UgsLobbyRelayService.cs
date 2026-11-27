using System;
using System.Threading.Tasks;
using UnityEngine;

#if LUKAMARI_UGS_ENABLED
using System.Collections.Generic;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Lobbies;
using Unity.Services.Lobbies.Models;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
#endif

namespace Lukamari.Networking
{
    /// <summary>
    /// Facade for Unity Gaming Services (Authentication, 4-digit Room Code Lobby, Unity Relay).
    /// Define LUKAMARI_UGS_ENABLED in Player Settings once UGS UPM packages are installed.
    /// </summary>
    public sealed class UgsLobbyRelayService : MonoBehaviour
    {
        public const int MaxPlayers = 5; // 1 Seeker + 4 Hiders
        public const float NetworkTickRateHz = 20f;
        public const float NetworkTickIntervalSec = 1f / NetworkTickRateHz;

        public string ActiveRoomCode { get; private set; }
        public string ActiveRelayJoinCode { get; private set; }
        public bool IsInitialized { get; private set; }
        public bool IsHost { get; private set; }

        public event Action<string> OnRoomCreated;
        public event Action<string> OnRoomJoined;
        public event Action<string> OnError;

        public async Task<bool> InitializeAsync()
        {
            if (IsInitialized)
            {
                return true;
            }

#if LUKAMARI_UGS_ENABLED
            try
            {
                await UnityServices.InitializeAsync();
                if (!AuthenticationService.Instance.IsSignedIn)
                {
                    await AuthenticationService.Instance.SignInAnonymouslyAsync();
                }

                IsInitialized = true;
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex.Message);
                return false;
            }
#else
            await Task.CompletedTask;
            IsInitialized = true;
            return true;
#endif
        }

        /// <summary>
        /// Allocates a Unity Relay host session (4 client connections) and creates a Lobby
        /// indexed by a 4-digit room code for Pasal Party mode.
        /// </summary>
        public async Task<string> CreatePrivateRoomAsync(string lobbyName = "LukamariRoom")
        {
            if (!IsInitialized && !await InitializeAsync())
            {
                return null;
            }

            string roomCode = GenerateFourDigitCode();
            IsHost = true;

#if LUKAMARI_UGS_ENABLED
            try
            {
                Allocation allocation = await RelayService.Instance.CreateAllocationAsync(MaxPlayers - 1);
                string relayJoinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

                CreateLobbyOptions options = new CreateLobbyOptions
                {
                    IsPrivate = false,
                    Data = new Dictionary<string, DataObject>
                    {
                        { "room_code", new DataObject(DataObject.VisibilityOptions.Public, roomCode, DataObject.IndexOptions.S1) },
                        { "relay_join_code", new DataObject(DataObject.VisibilityOptions.Member, relayJoinCode) }
                    }
                };

                await LobbyService.Instance.CreateLobbyAsync(lobbyName, MaxPlayers, options);
                ActiveRoomCode = roomCode;
                ActiveRelayJoinCode = relayJoinCode;
                OnRoomCreated?.Invoke(roomCode);
                return roomCode;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex.Message);
                return null;
            }
#else
            await Task.CompletedTask;
            ActiveRoomCode = roomCode;
            ActiveRelayJoinCode = "LOCAL_MOCK";
            OnRoomCreated?.Invoke(roomCode);
            return roomCode;
#endif
        }

        /// <summary>
        /// Joins a Pasal Party room using a 4-digit room code and retrieves the Relay join code.
        /// </summary>
        public async Task<bool> JoinRoomByCodeAsync(string fourDigitCode)
        {
            if (!IsInitialized && !await InitializeAsync())
            {
                return false;
            }

            IsHost = false;

#if LUKAMARI_UGS_ENABLED
            try
            {
                QueryLobbiesOptions query = new QueryLobbiesOptions
                {
                    Count = 1,
                    Filters = new List<QueryFilter>
                    {
                        new QueryFilter(QueryFilter.FieldOptions.S1, fourDigitCode, QueryFilter.OpOptions.EQ)
                    }
                };

                QueryResponse response = await LobbyService.Instance.QueryLobbiesAsync(query);
                if (response.Results == null || response.Results.Count == 0)
                {
                    OnError?.Invoke("Room not found.");
                    return false;
                }

                Lobby joined = await LobbyService.Instance.JoinLobbyByIdAsync(response.Results[0].Id);
                if (joined.Data != null && joined.Data.TryGetValue("relay_join_code", out DataObject relayData))
                {
                    ActiveRelayJoinCode = relayData.Value;
                    await RelayService.Instance.JoinAllocationAsync(ActiveRelayJoinCode);
                }

                ActiveRoomCode = fourDigitCode;
                OnRoomJoined?.Invoke(fourDigitCode);
                return true;
            }
            catch (Exception ex)
            {
                OnError?.Invoke(ex.Message);
                return false;
            }
#else
            await Task.CompletedTask;
            ActiveRoomCode = fourDigitCode;
            ActiveRelayJoinCode = "LOCAL_MOCK";
            OnRoomJoined?.Invoke(fourDigitCode);
            return true;
#endif
        }

        private static string GenerateFourDigitCode()
        {
            return UnityEngine.Random.Range(1000, 10000).ToString();
        }
    }
}
