namespace DiU
{
    using System.Collections;
    using Unity.Netcode;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    public class TitleScreenManager : MonoBehaviour
    {
        [Header("Press Start Menu")]
        [SerializeField] private CanvasGroup pressStartMenuCanvasGroup;
        private Coroutine fadeOutPressStartMenuCoroutine;

        [SerializeField] private float fadeTime = 1f;

        [Header("Character Menu")]
        [SerializeField] private CanvasGroup characterMenuCanvasGroup;
        [SerializeField] private GameObject[] characterMenuButtons;
        private Coroutine fadeInCharacterMenuCoroutine;

        public void StartGame()
        {
            NetworkManager.Singleton.StartHost();

            FadeOutPressStartMenu();

            FadeInCharacterMenu();
        }

        private void FadeOutPressStartMenu()
        {
            if(fadeOutPressStartMenuCoroutine != null)
            {
                StopCoroutine(fadeOutPressStartMenuCoroutine);
            }

            fadeOutPressStartMenuCoroutine = StartCoroutine(FadeOutPressStartMenuCoroutine(fadeTime));
        }

        private IEnumerator FadeOutPressStartMenuCoroutine(float durationOfFade)
        {
            float timeElapsed = 0f;
            float startingAlpha = pressStartMenuCanvasGroup.alpha;

            while (timeElapsed < durationOfFade)
            {
                pressStartMenuCanvasGroup.alpha = Mathf.Lerp(startingAlpha, 0f, timeElapsed / durationOfFade);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
        }

        private void FadeInCharacterMenu()
        {
            if (fadeInCharacterMenuCoroutine != null)
            {
                StopCoroutine(fadeInCharacterMenuCoroutine);
            }

            fadeInCharacterMenuCoroutine = StartCoroutine(FadeInCharacterMenuCoroutine(fadeTime));

            for(var i = 0; i < characterMenuButtons.Length; i++)
            {
                if(characterMenuButtons[i] == null)
                {
                    continue;
                }

                characterMenuButtons[i].SetActive(true);
            }
        }

        private IEnumerator FadeInCharacterMenuCoroutine(float durationOfFade)
        {
            float timeElapsed = 0f;
            float startingAlpha = characterMenuCanvasGroup.alpha;

            while (timeElapsed < durationOfFade)
            {
                characterMenuCanvasGroup.alpha = Mathf.Lerp(startingAlpha, 1f, timeElapsed / durationOfFade);
                timeElapsed += Time.deltaTime;
                yield return null;
            }
        }

        public void StartNewGame()
        {
            WorldSaveGameManager.Instance.StartNewGame();
        }
    }
}
