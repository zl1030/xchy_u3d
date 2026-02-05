using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

namespace GameFramework
{
    public class ProcedureChangeScene : ProcedureBase
    {
        private bool _isChanging = false;

        public override void OnEnter(IFsm<ProcedureManager> fsm)
        {
            base.OnEnter(fsm);
            _isChanging = true;

            // 获取目标场景名 (从 Blackboard)
            string nextScene = fsm.GetData<string>("NextScene");
            if (string.IsNullOrEmpty(nextScene))
            {
                Debug.LogError("[ProcedureChangeScene] NextScene is null or empty!");
                return;
            }

            Debug.Log($"[Procedure] Change Scene to: {nextScene}");
            
            // 1. 暂停游戏逻辑 (可选)
            GameApp.Instance.TimeManager.Pause();

            // 2. 打开 Loading 界面
            GameApp.Instance.UIManager.OpenWindow("LoadingWindow");

            // 3. 卸载旧资源 (GC)
            Resources.UnloadUnusedAssets();
            GC.Collect();

            // 4. 开始异步加载
            GameApp.Instance.StartCoroutine(LoadSceneRoutine(fsm, nextScene));
        }

        private IEnumerator LoadSceneRoutine(IFsm<ProcedureManager> fsm, string sceneName)
        {
            // 模拟最小加载时间，防止 Loading 闪烁
            float startTime = Time.realtimeSinceStartup;

            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            op.allowSceneActivation = false;

            while (op.progress < 0.9f)
            {
                // TODO: 更新 Loading 进度条
                // float progress = op.progress;
                yield return null;
            }

            // 确保显示 Loading 至少 0.5 秒
            while (Time.realtimeSinceStartup - startTime < 0.5f)
            {
                yield return null;
            }

            op.allowSceneActivation = true;
            while (!op.isDone) yield return null;

            OnLoadComplete(fsm);
        }

        private void OnLoadComplete(IFsm<ProcedureManager> fsm)
        {
            Debug.Log("[Procedure] Scene Load Complete.");
            
            // 5. 关闭 Loading 界面
            GameApp.Instance.UIManager.CloseWindow("LoadingWindow");

            // 6. 恢复游戏逻辑
            GameApp.Instance.TimeManager.Resume();

            _isChanging = false;

            // 7. 切换到主流程 (或根据 Blackboard 决定)
            ChangeState<ProcedureMain>(fsm);
        }
    }
}