using System;
using Lukamari.AI;
using Lukamari.Input;
using Lukamari.Movement;
using UnityEngine;

namespace Lukamari.Networking
{
    public enum SlotControlType : byte
    {
        LocalHuman = 0,
        RemoteHuman = 1,
        AIBot = 2
    }

    /// <summary>
    /// Manages the 5 match slots (0..4: 1 Seeker + 4 Hiders) and executes 1-frame AI bot
    /// backfill whenever a remote client disconnects (docs/technical_and_liveops.md).
    /// </summary>
    public sealed class PlayerSlotManager : MonoBehaviour
    {
        public const int MaxSlots = 5;

        [Serializable]
        public sealed class PlayerSlot
        {
            public int slotIndex;
            public CharacterMotor motor;
            public LocalPlayerInput localInput;
            public NetworkInput networkInput;
            public AIControllerInput aiInput;
            public MonoBehaviour aiBrainBehaviour; // SeekerAIController or HiderAIController

            [NonSerialized] public SlotControlType controlType;
            [NonSerialized] public ulong assignedClientId;
            [NonSerialized] public bool isOccupiedByHuman;
        }

        [SerializeField] private PlayerSlot[] slots = new PlayerSlot[MaxSlots];

        public event Action<int, ulong> OnSlotBackfilledWithBot;

        public void BindLocalHuman(int slotIndex, ulong localClientId)
        {
            if (!IsValidSlot(slotIndex))
            {
                return;
            }

            PlayerSlot slot = slots[slotIndex];
            slot.assignedClientId = localClientId;
            slot.isOccupiedByHuman = true;
            slot.controlType = SlotControlType.LocalHuman;

            SetAIBrainEnabled(slot, false);
            if (slot.motor != null && slot.localInput != null)
            {
                slot.motor.SetInputProvider(slot.localInput);
            }
        }

        public void BindRemoteHuman(int slotIndex, ulong remoteClientId)
        {
            if (!IsValidSlot(slotIndex))
            {
                return;
            }

            PlayerSlot slot = slots[slotIndex];
            slot.assignedClientId = remoteClientId;
            slot.isOccupiedByHuman = true;
            slot.controlType = SlotControlType.RemoteHuman;

            SetAIBrainEnabled(slot, false);
            if (slot.networkInput != null)
            {
                slot.networkInput.BindClient(remoteClientId);
            }

            if (slot.motor != null && slot.networkInput != null)
            {
                slot.motor.SetInputProvider(slot.networkInput);
            }
        }

        public void BindAIBot(int slotIndex)
        {
            if (!IsValidSlot(slotIndex))
            {
                return;
            }

            PlayerSlot slot = slots[slotIndex];
            slot.isOccupiedByHuman = false;
            slot.controlType = SlotControlType.AIBot;

            SetAIBrainEnabled(slot, true);
            if (slot.motor != null && slot.aiInput != null)
            {
                slot.motor.SetInputProvider(slot.aiInput);
            }
        }

        /// <summary>
        /// Called on the Host when OnClientDisconnect fires.
        /// Hot-swaps the disconnected player's CharacterMotor to AIControllerInput within 1 frame.
        /// </summary>
        public void HandleClientDisconnected(ulong disconnectedClientId)
        {
            for (int i = 0; i < slots.Length; i++)
            {
                PlayerSlot slot = slots[i];
                if (slot != null && slot.isOccupiedByHuman && slot.assignedClientId == disconnectedClientId)
                {
                    BindAIBot(i);
                    OnSlotBackfilledWithBot?.Invoke(i, disconnectedClientId);
                    return;
                }
            }
        }

        public PlayerSlot GetSlot(int slotIndex)
        {
            return IsValidSlot(slotIndex) ? slots[slotIndex] : null;
        }

        private bool IsValidSlot(int slotIndex)
        {
            return slots != null && slotIndex >= 0 && slotIndex < slots.Length && slots[slotIndex] != null;
        }

        private static void SetAIBrainEnabled(PlayerSlot slot, bool enabledState)
        {
            if (slot.aiBrainBehaviour != null)
            {
                slot.aiBrainBehaviour.enabled = enabledState;
            }
        }
    }
}
