using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    // UI 组件引用
    public TMP_Text actionPointsText;
    public TMP_Text storyText;
    public Button option1Button;
    public Button option2Button;
    public Button option3Button;
    public TMP_Text option1Text;
    public TMP_Text option2Text;
    public TMP_Text option3Text;

    // 游戏状态
    private int currentActionPoints = 3;
    private int maxActionPoints = 3;
    private string currentNodeId = "START";

    // 用一个简单的 Dictionary 存储节点数据（以后可以换成 JSON 或 ScriptableObject）
    private Dictionary<string, StoryNode> storyNodes = new Dictionary<string, StoryNode>();

    void Start()
    {
        InitializeStoryNodes();
        UpdateUI();
    }

    void InitializeStoryNodes()
    {
        // 节点 START：开场
        storyNodes["START"] = new StoryNode(
            "年长者总是习惯于爱人而无所求，好似本当如此。意外于赘余的回报与情愫，使年幼者的眷恋生潮洇湿。",
            new List<StoryOption> {
                new StoryOption("焦头烂额，前往梨园寻求帮助", "INVESTIGATE"),
                new StoryOption("解决流言，找到歌舞厅负责人", "TALK"),
                new StoryOption("守在家里，担心照顾流芜", "OBSERVE")
            }
        );

        // 节点 INVESTIGATE
        storyNodes["INVESTIGATE"] = new StoryNode(
            "君蘅悄悄推开密室的木门。昏暗的烛光下，她看到几个瑟缩在角落的女孩——她们的眼神惊恐而麻木。一个女童紧紧抓着另一个少女的衣角。",
            new List<StoryOption> {
                new StoryOption("【继续】上前询问女孩们", "ASK_GIRLS"),
                new StoryOption("【返回】先回去告诉流芜", "BACK_TO_LIUWU")
            }
        );

        // 节点 TALK
        storyNodes["TALK"] = new StoryNode(
            "君蘅找到何文辙，压低声音说了密室的发现。何文辙的脸色瞬间变得苍白，手指微微颤抖：“你……你确定？那些人……明天就要来带走她们。”",
            new List<StoryOption> {
                new StoryOption("【质问】你知道这件事？", "CONFRONT"),
                new StoryOption("【求助】我们得救她们出去", "RESCUE")
            }
        );

        // 节点 OBSERVE（先简单复用）
        storyNodes["OBSERVE"] = new StoryNode(
            "君蘅注意到后台的管事今晚格外紧张，反复检查着一扇上锁的门。门外，几个陌生男人正在低声交谈，听口音不像本地人。",
            new List<StoryOption> {
                new StoryOption("【跟踪】跟着管事看看", "INVESTIGATE"),
                new StoryOption("【汇报】去告诉流芜", "BACK_TO_LIUWU")
            }
        );

        // 临时占位节点（后续再扩展）
        storyNodes["ASK_GIRLS"] = new StoryNode("（待续：询问女孩们的故事）", new List<StoryOption>());
        storyNodes["BACK_TO_LIUWU"] = new StoryNode("（待续：流芜的反应）", new List<StoryOption>());
        storyNodes["CONFRONT"] = new StoryNode("（待续：质问何文辙）", new List<StoryOption>());
        storyNodes["RESCUE"] = new StoryNode("（待续：营救计划）", new List<StoryOption>());
    }

    public void MakeChoice(string nextNodeId)
    {
        if (currentActionPoints <= 0)
        {
            storyText.text = "行动点已耗尽，本回合结束。";
            return;
        }

        // 消耗 1 点行动点
        currentActionPoints--;

        // 跳转到下一个节点
        if (storyNodes.ContainsKey(nextNodeId))
        {
            currentNodeId = nextNodeId;
            UpdateUI();
        }
        else
        {
            Debug.LogWarning("找不到节点: " + nextNodeId);
        }
    }

    void UpdateUI()
    {
        // 更新行动点显示
        actionPointsText.text = $"行动点: {currentActionPoints}/{maxActionPoints}";

        // 获取当前节点
        StoryNode node = storyNodes[currentNodeId];
        storyText.text = node.storyText;

        // 更新按钮
        List<StoryOption> options = node.options;

        // 根据选项数量显示/隐藏按钮
        option1Button.gameObject.SetActive(options.Count > 0);
        option2Button.gameObject.SetActive(options.Count > 1);
        option3Button.gameObject.SetActive(options.Count > 2);

        if (options.Count > 0)
        {
            option1Text.text = options[0].optionText;
            // 临时绑定：需要先移除旧的监听
            option1Button.onClick.RemoveAllListeners();
            string targetId = options[0].targetNodeId;
            option1Button.onClick.AddListener(() => MakeChoice(targetId));
        }

        if (options.Count > 1)
        {
            option2Text.text = options[1].optionText;
            option2Button.onClick.RemoveAllListeners();
            string targetId = options[1].targetNodeId;
            option2Button.onClick.AddListener(() => MakeChoice(targetId));
        }

        if (options.Count > 2)
        {
            option3Text.text = options[2].optionText;
            option3Button.onClick.RemoveAllListeners();
            string targetId = options[2].targetNodeId;
            option3Button.onClick.AddListener(() => MakeChoice(targetId));
        }

        // 如果行动点耗尽，禁用所有按钮
        bool canAct = currentActionPoints > 0;
        option1Button.interactable = canAct && options.Count > 0;
        option2Button.interactable = canAct && options.Count > 1;
        option3Button.interactable = canAct && options.Count > 2;
    }
}

// 数据类：故事节点
[System.Serializable]
public class StoryNode
{
    public string storyText;
    public List<StoryOption> options;

    public StoryNode(string text, List<StoryOption> opts)
    {
        storyText = text;
        options = opts;
    }
}

// 数据类：选项
[System.Serializable]
public class StoryOption
{
    public string optionText;
    public string targetNodeId;

    public StoryOption(string text, string target)
    {
        optionText = text;
        targetNodeId = target;
    }
}