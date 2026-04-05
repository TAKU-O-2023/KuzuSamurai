using UnityEngine;
using UnityEngine.SceneManagement;

namespace KuzuSamurai.Combat
{
    public static class SceneFlow
    {
        public static void LoadStageSelect()
        {
            SceneManager.LoadScene("StageSelect");
        }

        public static void LoadGame()
        {
            SceneManager.LoadScene("Game");
        }

        public static void LoadResult()
        {
            SceneManager.LoadScene("Result");
        }

        public static void LoadTitle()
        {
            SceneManager.LoadScene("Title");
        }
    }
}