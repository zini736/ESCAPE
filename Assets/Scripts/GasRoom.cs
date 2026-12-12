using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class GasRoom : MonoBehaviour
{
    [Header("煤气浓度设置")]
    public float gasLevel = 0f;

    public float gasIncreaseRate = 10f;

    public float dangerThreshold = 60f;

    public float ignitionThreshold = 80f;

    private HashSet<GameObject> leakSources =
        new HashSet<GameObject>();

    private bool dangerReported = false;

    private void Update()
    {
        // 清理已经销毁的煤气罐
        leakSources.RemoveWhere(source => source == null);

        // 有煤气罐正在泄漏
        if (leakSources.Count > 0)
        {
            gasLevel += gasIncreaseRate *
                        leakSources.Count *
                        Time.deltaTime;

            gasLevel = Mathf.Clamp(gasLevel, 0f, 100f);
        }

        // 进入危险状态
        if (gasLevel >= dangerThreshold && !dangerReported)
        {
            dangerReported = true;

            Debug.Log("警告！房间煤气浓度过高！");
        }
        if (gasLevelText != null)
        {
            gasLevelText.text = "煤气浓度：" + Mathf.RoundToInt(gasLevel) + "%";
        }
    }
    // UI显示
    [Header("UI显示")]
    public TMP_Text gasLevelText;

    // 开始泄漏
    public void StartLeak(GameObject source)
    {
        if (source != null)
        {
            leakSources.Add(source);

            Debug.Log("煤气开始泄漏！");
        }
    }

    // 停止泄漏
    public void StopLeak(GameObject source)
    {
        if (source != null)
        {
            leakSources.Remove(source);

            Debug.Log("煤气泄漏停止！");
        }
    }

    // 判断能否引爆
    public bool CanIgnite()
    {
        return gasLevel >= ignitionThreshold;
    }
}