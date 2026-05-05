using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Loading_Manager : MonoBehaviour
{
    [SerializeField] private GameObject loadingPanel; 
    [SerializeField] private Image loadingIcon;      // 旋转图标
    [SerializeField] private float rotationSpeed = 120f; // 旋转速度

    private AsyncOperation _asyncLoad; // 用于异步加载

    public void StartLoading(string _sceneNanme)
    {
        loadingPanel.SetActive(true);

        DisableAllInteractiveUI();

        StartCoroutine(LoadSceneAsync(_sceneNanme));
    }

    private System.Collections.IEnumerator LoadSceneAsync(string sceneName)
    {
        _asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        _asyncLoad.allowSceneActivation = false; // 阻止自动激活

        while (!_asyncLoad.isDone)
        {
            // 旋转加载图标
            loadingIcon.transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);

            // 当加载进度 >=90% 时自动激活场景（避免卡在 0.9）
            if (_asyncLoad.progress >= 0.9f)
            {
                _asyncLoad.allowSceneActivation = true;
            }

            yield return null;
        }
    }

    private void DisableAllInteractiveUI()
    {
        // 获取所有 Button 并禁用
        foreach (Button btn in FindObjectsOfType<Button>())
            btn.interactable = false;

        // 
        // foreach (InputField field in FindObjectsOfType<InputField>())
        //     field.readOnly = true;
    }
}
