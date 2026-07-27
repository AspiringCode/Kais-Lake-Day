using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LakeSafe.Kai
{
    public sealed class CampaignReplay : MonoBehaviour
    {
        public void Replay()
        {
            var active = SceneManager.GetActiveScene();
            if (active.buildIndex < 0)
                throw new InvalidOperationException("Active campaign scene is not in build settings.");

            SceneManager.LoadScene(active.buildIndex, LoadSceneMode.Single);
        }
    }
}
