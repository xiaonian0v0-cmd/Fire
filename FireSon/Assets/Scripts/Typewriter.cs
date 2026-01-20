using UnityEngine;
using TMPro;      // 必须引用，因为我们要操作 TextMeshPro
using DG.Tweening; // 必须引用，因为我们要调用 DOTween 方法

public class Typewriter : MonoBehaviour
{
    public TMP_Text textDisplay; // 在 Inspector 面板把你的 TextMeshPro 拖进去
    public string fullText = "你好，我是来自底层系统的指令，正在初始化程序...";
    public float timePerChar = 0.05f; // 每个字花费的时间，方便控制节奏

    void Start()
    {
        PlayTypewriter();
    }

    public void PlayTypewriter()
    {
        // 1. 设置文本内容
        // 含义：先把所有的文字一次性塞给 TMP 组件，但是由于下面我们会隐藏它们，玩家看不出来。
        textDisplay.text = fullText;

        // 2. 初始状态归零
        // 含义：maxVisibleCharacters 是 TMP 的一个属性，设为 0 代表“一个字也不显示”。
        textDisplay.maxVisibleCharacters = 0;

        // 3. 计算总时长
        // 含义：工业界习惯按字数算时间。10个字 * 每个字0.1s = 总共播1秒。
        float totalDuration = fullText.Length * timePerChar;

        // 4. 执行核心动画 (关键步骤)
        // DOTween.To() 接受四个主要部分：
        DOTween.To(
            () => textDisplay.maxVisibleCharacters,        // A.【Getter取值器】：告诉 DOTween 动画从哪里开始计数
            x => textDisplay.maxVisibleCharacters = x,      // B.【Setter赋值器】：每帧把计算出的新数字 x 赋给组件
            fullText.Length,                                // C.【目标值】：一直数到这段文字的总长度
            totalDuration                                   // D.【持续时间】：整个过程花多久完成
        )
        .SetEase(Ease.Linear) // E.【设置缓动】：必须是 Linear（线性），否则打字会前慢后快或者忽快忽慢
        .OnComplete(() => {
            // F.【完成回调】：打字结束后的逻辑写在这里
            Debug.Log("打字机效果播放完毕！");
        });
    }
}
