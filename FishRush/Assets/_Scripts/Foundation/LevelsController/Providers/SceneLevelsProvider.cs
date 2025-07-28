using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLevelsProvider : MonoBehaviour, ILevelProvider
{
	[SerializeField] private bool activateNewScene;

	private int currentScene = -1;

	public int LevelsCount => SceneManager.sceneCountInBuildSettings - 1;

	public event Action OnLevelLoaded;

	public void LoadLevel(int number)
	{
		StartCoroutine(LoadLevelRoutine(number));
	}

	public void Reload()
	{ 
		StartCoroutine(ReloadLevelRoutine());
	}

	private IEnumerator LoadLevelRoutine(int number)
	{
#if UNITY_EDITOR
		if (SceneTester.Enabled)
		{
			yield return StartCoroutine(LoadTestSceneRoutine());
		}
		else
#endif
		{
			yield return UnloadScenes(1);
			currentScene = number;
			yield return StartCoroutine(LoadSceneRoutine());
		}

		yield return null;

		OnLevelLoaded?.Invoke();
	}

	private IEnumerator ReloadLevelRoutine()
	{
#if UNITY_EDITOR
		if (SceneTester.Enabled)
		{
			yield return StartCoroutine(ReloadTestSceneRoutine());
		}
		else
#endif
		{
			yield return StartCoroutine(UnloadSceneRoutine());
			yield return StartCoroutine(LoadSceneRoutine());
		}

		yield return null;

		OnLevelLoaded?.Invoke();
	}

	private IEnumerator LoadTestSceneRoutine()
	{
		yield return UnloadScenes(2);
		yield return ReloadTestSceneRoutine();
	}

	private IEnumerator ReloadTestSceneRoutine()
	{
		var scene = SceneManager.GetSceneAt(1);
		var path = scene.path;

		yield return SceneManager.UnloadSceneAsync(scene);
		yield return SceneManager.LoadSceneAsync(path, LoadSceneMode.Additive);

		if (activateNewScene)
        {
			SceneManager.SetActiveScene(SceneManager.GetSceneAt(1));
		}

		yield return null;
	}

	private IEnumerator UnloadSceneRoutine()
	{
		if (currentScene > 0)
        {
			yield return SceneManager.UnloadSceneAsync(currentScene);
		}
	}

	private IEnumerator LoadSceneRoutine()
	{
		yield return SceneManager.LoadSceneAsync(currentScene, LoadSceneMode.Additive);
		if (activateNewScene)
        {
			SceneManager.SetActiveScene(SceneManager.GetSceneAt(1));
		}
	}

	private IEnumerator UnloadScenes(int startFrom)
	{
		for (var i = startFrom; i < SceneManager.sceneCount; i++)
        {
			yield return SceneManager.UnloadSceneAsync(SceneManager.GetSceneAt(i));
		}
	}
}