using System;
using System.Collections.Generic;
using UnityEngine;

namespace Ghostline
{
    public class SectorProgressionController : MonoBehaviour
    {
        [SerializeField] private int requiredFragments = 3;
        [SerializeField] private List<GameObject> sectorBarriers = new List<GameObject>();
        [SerializeField] private List<GhostEntityController> sectorGhosts = new List<GhostEntityController>();
        [SerializeField] private List<Transform> huntCheckpoints = new List<Transform>();

        public event Action<int, int> FragmentProgressUpdated;
        public event Action<int> BarrierUnlocked;
        public event Action<Transform> HuntCheckpointAdvanced;
        public event Action SectorCleared;

        private int collectedFragments;
        // private int currentBarrierCount;
        private int currentHuntIndex;
        private int unlockedBarrierCount;

        private void OnEnable()
        {
            sectorGhosts = new List<GhostEntityController>(FindObjectsByType<GhostEntityController>(FindObjectsInactive.Include, FindObjectsSortMode.None));
            requiredFragments = sectorGhosts.Count;
            foreach (GhostEntityController ghost in sectorGhosts) ghost.GhostBanished += HandleGhostBanished;      
        }

        private void OnDisable()
        {
            foreach (GhostEntityController ghost in sectorGhosts)
            {
                if (ghost != null) ghost.GhostBanished -= HandleGhostBanished;
            }
        }

        private void Start() => FragmentProgressUpdated?.Invoke(collectedFragments, requiredFragments);


        public void CollectFragment()
        {
            collectedFragments = Mathf.Min(requiredFragments, collectedFragments + 1);
            FragmentProgressUpdated?.Invoke(collectedFragments, requiredFragments);
            AdvanceHuntCheckpoint();
            EvaluateSectorCompletion();
        }

        public void UnlockNextBarrier()
        {
            if (unlockedBarrierCount >= sectorBarriers.Count) return;
            GameObject barrier = sectorBarriers[unlockedBarrierCount];
            if (barrier != null) barrier.SetActive(false);
            unlockedBarrierCount++;
            BarrierUnlocked?.Invoke(unlockedBarrierCount);
        }

        private void HandleGhostBanished(GhostEntityController ghost)
        {
            UnlockNextBarrier();
            CollectFragment();
        }

        private void AdvanceHuntCheckpoint()
        {
          if (huntCheckpoints.Count == 0) return;
          currentHuntIndex = Mathf.Min(huntCheckpoints.Count - 1, currentHuntIndex + 1);
          Transform  checkpoint = huntCheckpoints[currentHuntIndex];
          if (checkpoint != null) HuntCheckpointAdvanced?.Invoke(checkpoint);
        }

        private void EvaluateSectorCompletion()
        {
            bool allFragmentsCollected = collectedFragments >= requiredFragments;
            bool allBarriersOpened = unlockedBarrierCount >= sectorBarriers.Count;
            if (collectedFragments >= requiredFragments) SectorCleared?.Invoke();
        }
    }
}