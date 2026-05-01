using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grid : MonoBehaviour {

    public enum CodeType
    {
        EMPTY,
        NORMAL,
        ROW,
        COLUMN_CLEAR,
        RAINBOW,
    }

    [System.Serializable]
    public struct Codes
    {
        public CodeType type;
        public GameObject codePrefab;
    }

    public enum HandType
    {
        HIGH_CARD,
        ONE_PAIR,
        TWO_PAIR,
        THREE_OF_A_KIND,
        STRAIGHT,
        FLUSH,
        FULL_HOUSE,
        FOUR_OF_A_KIND,
        STRAIGHT_FLUSH,
        ROYAL_FLUSH,
    }

    public struct MatchResult
    {
        public List<CodePrefab> matchedCodes;
        public int matchCount;
        public CodeColor.Rank rank;
        public CodeColor.Suit suit;
        public int centerX;
        public int centerY;
        public HandType handType;
        public bool isRainbow;
        public bool isColumnClear;
    }

    public Sprite rainbowSprite;

    public bool isTestMode = false;

    public float fillTime = 0.1f;

    public int Grid_H = 0;

    public int Grid_V = 0;

    public GameObject bgCode;

    public Codes[] NomalCodes;

    public Dictionary<CodeType, GameObject> piecePrefabDict;

    public Sprite five;

    public Sprite fow;

    public Sprite lianxu;

    private CodePrefab[,] gridCodes;

    private CodePrefab StartCode;

    private CodePrefab EndCode;

    private SystemUI SystemUIComponent;

    private GameOver gameOverComponent;

    public SystemUI getSystemUI {
        get { return SystemUIComponent; }
    }

    private void Awake()
    {
        piecePrefabDict = new Dictionary<CodeType, GameObject>();

        SystemUIComponent = GetComponent<SystemUI>();

        gameOverComponent = GetComponent<GameOver>();

        gameOverComponent.initGameOver(60 , this);
        //初始化网格大小
        gridCodes = new CodePrefab[Grid_H , Grid_V];

        //初始化预制体对象
        for (int i = 0; i < NomalCodes.Length; i++)
        {
            if (!piecePrefabDict.ContainsKey(NomalCodes[i].type))
            {
                piecePrefabDict.Add(NomalCodes[i].type, NomalCodes[i].codePrefab);
            }
        }
    }

    void Start () {
        GridDraw();

        //创建空节点
        for (int i = 0; i < Grid_H; i++)
        {
            for (int j = 0; j < Grid_V; j++)
            {
                SpawnNewPiece(i, j, CodeType.EMPTY);
            }
        }

        StartCoroutine(fillAll());
    }

    //绘制网格
    private void GridDraw() {
        for (int i = 0; i < Grid_H; i++) {
            for (int j = 0; j < Grid_V; j++) {
                GameObject BGCode = Instantiate(bgCode, NumToVector(i, j), Quaternion.identity);
                BGCode.transform.parent = transform;
            }
        }
    }
    
    //创建方块对象
    public void SpawnNewPiece(int x, int y , CodeType type) {

        GameObject code = Instantiate(piecePrefabDict[type], NumToVector(x , y) , Quaternion.identity);

        code.transform.parent = transform;

        CodePrefab codePrefab = code.GetComponent<CodePrefab>();

        codePrefab.initPos(x ,y , this , type);

        gridCodes[x, y] = codePrefab;
    }

    //将数组转换为坐标
    public Vector2 NumToVector(int x, int y) {
        Vector2 v = new Vector2(x - (int)(Grid_H*0.5f + 0.5f) , (int)(Grid_V*0.5f - 1.5f) - y);
        return v;
    }

    //填充所有空节点
    public IEnumerator fillAll() {
        bool isClear = true;
        int count = 0;
        while (isClear) {
            yield return new WaitForSeconds(fillTime);
            while (!fillRow())
            {
                yield return new WaitForSeconds(fillTime);
            }
            isClear = clearAllCode();
            count++;
        }
        if (count >= 2) {
            SystemUIComponent.playScore(lianxu);
            gameOverComponent.addScore(count * 5);
            gameOverComponent.addTime((int)(count * 1.5f));
        }
    }

    //行单位填充空节点
    private bool fillRow() {
        //用于判断是否全部填充
        bool isNeed = true;

        for (int i = 0; i < Grid_H; i++)
        {
            for (int y = 0; y < Grid_V; y++)
            {
                //判断当前结点是否为空节点
                if (gridCodes[i, y].getCodeType == CodeType.EMPTY)
                {
                    isNeed = false;

                    Destroy(gridCodes[i, y].gameObject);

                    GameObject code = Instantiate(piecePrefabDict[CodeType.NORMAL], NumToVector(i, -1), Quaternion.identity);

                    code.transform.parent = transform;

                    CodePrefab codePrefab = code.GetComponent<CodePrefab>();

                    codePrefab.initPos(i, -1, this, CodeType.NORMAL);

                    codePrefab.getColorComponent.SetRandomCard();

                    for (int c = y-1; c >= 0; c--)
                    {
                        gridCodes[i, c].getMoveComponent.MoveToPos(i, c + 1, fillTime);

                        gridCodes[i, c + 1] = gridCodes[i, c];
                    }

                    codePrefab.getMoveComponent.MoveToPos(i, 0, fillTime);

                    gridCodes[i, 0] = codePrefab;

                    break;
                }
            }
        }

        return isNeed;
    }

    public void ClearColumn(int columnX)
    {
        for (int y = 0; y < Grid_V; y++)
        {
            if (gridCodes[columnX, y].getCodeType != CodeType.EMPTY)
            {
                CodePrefab originalCode = gridCodes[columnX, y];
                scoreManager(1);
                SpawnNewPiece(columnX, y, CodeType.EMPTY);
                originalCode.ClearCode();
            }
        }
    }

    public void Clear6x6Area(int centerX, int centerY)
    {
        int startX = Mathf.Max(0, centerX - 2);
        int endX = Mathf.Min(Grid_H - 1, centerX + 3);
        int startY = Mathf.Max(0, centerY - 2);
        int endY = Mathf.Min(Grid_V - 1, centerY + 3);

        for (int x = startX; x <= endX; x++)
        {
            for (int y = startY; y <= endY; y++)
            {
                if (gridCodes[x, y].getCodeType != CodeType.EMPTY)
                {
                    CodePrefab originalCode = gridCodes[x, y];
                    scoreManager(1);
                    SpawnNewPiece(x, y, CodeType.EMPTY);
                    originalCode.ClearCode();
                }
            }
        }
    }

    public void SpawnSpecialCode(int x, int y, CodeType specialType, CodeColor.Rank rank, CodeColor.Suit suit)
    {
        if (gridCodes[x, y].getCodeType != CodeType.EMPTY)
        {
            Destroy(gridCodes[x, y].gameObject);
        }

        GameObject code = Instantiate(piecePrefabDict[CodeType.NORMAL], NumToVector(x, y), Quaternion.identity);
        code.transform.parent = transform;

        CodePrefab codePrefab = code.GetComponent<CodePrefab>();
        codePrefab.initPos(x, y, this, specialType);

        if (specialType == CodeType.RAINBOW)
        {
            RainbowEffect rainbowEffect = code.GetComponent<RainbowEffect>();
            if (rainbowEffect == null)
            {
                rainbowEffect = code.AddComponent<RainbowEffect>();
            }
            rainbowEffect.ManualInitialize();
            rainbowEffect.cycleSpeed = 1.5f;
            rainbowEffect.saturation = 1f;
            rainbowEffect.value = 1f;
            rainbowEffect.StartRainbow();
        }
        else if (specialType == CodeType.COLUMN_CLEAR)
        {
            codePrefab.getColorComponent.SetCard(suit, rank);
            
            ColorHighlight highlight = code.GetComponent<ColorHighlight>();
            if (highlight == null)
            {
                highlight = code.AddComponent<ColorHighlight>();
            }
            highlight.ManualInitialize();
            highlight.highlightIntensity = 0.4f;
            highlight.enablePulse = true;
            highlight.pulseSpeed = 0.8f;
            highlight.SetHighlight(true);
        }
        else
        {
            codePrefab.getColorComponent.SetCard(suit, rank);
        }

        gridCodes[x, y] = codePrefab;
    }

    public bool clearAllCode() {
        bool isClear = false;
        HashSet<CodePrefab> processedCodes = new HashSet<CodePrefab>();
        
        for (int x = 0; x < Grid_H; x ++) {
            for (int y = 0; y < Grid_V; y++)
            {
                if (gridCodes[x, y].getCodeType != CodeType.EMPTY && !processedCodes.Contains(gridCodes[x, y])) {
                    MatchResult result = getMatchResult(gridCodes[x , y] , x , y);
                    if (IsValidHandToClear(result.handType)) {
                        isClear = true;
                        scoreManager(result.matchCount);
                        
                        int spawnX = result.centerX;
                        int spawnY = result.centerY;
                        bool spawnSpecial = false;
                        CodeType specialType = CodeType.NORMAL;

                        if (result.isRainbow)
                        {
                            spawnSpecial = true;
                            specialType = CodeType.RAINBOW;
                        }
                        else if (result.isColumnClear)
                        {
                            spawnSpecial = true;
                            specialType = CodeType.COLUMN_CLEAR;
                        }

                        foreach (CodePrefab c in result.matchedCodes) {
                            processedCodes.Add(c);
                            
                            if (spawnSpecial && c.getX == spawnX && c.getY == spawnY)
                            {
                                continue;
                            }
                            
                            SpawnNewPiece(c.getX, c.getY, CodeType.EMPTY);
                            c.ClearCode();
                        }

                        if (spawnSpecial)
                        {
                            SpawnSpecialCode(spawnX, spawnY, specialType, result.rank, result.suit);
                        }
                    }
                }
            }
        }

        return isClear;
    }

    private bool IsStraight(List<CodeColor.Rank> ranks)
    {
        if (ranks.Count < 5) return false;

        List<int> values = new List<int>();
        foreach (CodeColor.Rank rank in ranks)
        {
            values.Add((int)rank);
        }
        values.Sort();

        for (int i = 1; i < values.Count; i++)
        {
            if (values[i] - values[i - 1] != 1)
            {
                return false;
            }
        }

        return true;
    }

    private bool IsRoyalFlush(List<CodeColor.Rank> ranks, List<CodeColor.Suit> suits)
    {
        if (ranks.Count < 5) return false;

        CodeColor.Suit firstSuit = suits[0];
        foreach (CodeColor.Suit suit in suits)
        {
            if (suit != firstSuit) return false;
        }

        HashSet<CodeColor.Rank> requiredRanks = new HashSet<CodeColor.Rank>
        {
            CodeColor.Rank.R_10,
            CodeColor.Rank.R_J,
            CodeColor.Rank.R_Q,
            CodeColor.Rank.R_K,
            CodeColor.Rank.R_A
        };

        foreach (CodeColor.Rank rank in ranks)
        {
            if (!requiredRanks.Contains(rank)) return false;
        }

        return ranks.Count >= 5;
    }

    private MatchResult CheckHorizontalMatch(int x, int y)
    {
        MatchResult result = new MatchResult();
        result.matchedCodes = new List<CodePrefab>();
        result.handType = HandType.HIGH_CARD;
        result.isRainbow = false;
        result.isColumnClear = false;

        if (gridCodes[x, y].getCodeType == CodeType.EMPTY)
        {
            return result;
        }

        CodeColor.Rank currentRank = gridCodes[x, y].getColorComponent.getRank;
        CodeColor.Suit currentSuit = gridCodes[x, y].getColorComponent.getSuit;

        List<CodePrefab> horizontalRankMatch = new List<CodePrefab>();
        List<CodePrefab> horizontalSuitMatch = new List<CodePrefab>();
        List<CodePrefab> horizontalStraightMatch = new List<CodePrefab>();

        horizontalRankMatch.Add(gridCodes[x, y]);
        horizontalSuitMatch.Add(gridCodes[x, y]);
        horizontalStraightMatch.Add(gridCodes[x, y]);

        for (int i = x + 1; i < Grid_H; i++)
        {
            if (gridCodes[i, y].getCodeType == CodeType.EMPTY) break;

            CodeColor.Rank rank = gridCodes[i, y].getColorComponent.getRank;
            CodeColor.Suit suit = gridCodes[i, y].getColorComponent.getSuit;

            if (rank == currentRank)
            {
                horizontalRankMatch.Add(gridCodes[i, y]);
            }

            if (suit == currentSuit)
            {
                horizontalSuitMatch.Add(gridCodes[i, y]);
            }

            int lastRankValue = (int)horizontalStraightMatch[horizontalStraightMatch.Count - 1].getColorComponent.getRank;
            if ((int)rank == lastRankValue + 1)
            {
                horizontalStraightMatch.Add(gridCodes[i, y]);
            }
            else if (rank != currentRank)
            {
                break;
            }
        }

        for (int i = x - 1; i >= 0; i--)
        {
            if (gridCodes[i, y].getCodeType == CodeType.EMPTY) break;

            CodeColor.Rank rank = gridCodes[i, y].getColorComponent.getRank;
            CodeColor.Suit suit = gridCodes[i, y].getColorComponent.getSuit;

            if (rank == currentRank)
            {
                horizontalRankMatch.Add(gridCodes[i, y]);
            }

            if (suit == currentSuit)
            {
                horizontalSuitMatch.Add(gridCodes[i, y]);
            }

            int firstRankValue = (int)horizontalStraightMatch[0].getColorComponent.getRank;
            if ((int)rank == firstRankValue - 1)
            {
                horizontalStraightMatch.Insert(0, gridCodes[i, y]);
            }
            else if (rank != currentRank)
            {
                break;
            }
        }

        int rankCount = horizontalRankMatch.Count;
        int suitCount = horizontalSuitMatch.Count;
        int straightCount = horizontalStraightMatch.Count;

        if (rankCount >= 5)
        {
            result.handType = HandType.FOUR_OF_A_KIND;
            result.isRainbow = true;
            result.matchedCodes = horizontalRankMatch;
        }
        else if (rankCount == 4)
        {
            result.handType = HandType.FOUR_OF_A_KIND;
            result.isColumnClear = true;
            result.matchedCodes = horizontalRankMatch;
        }
        else if (rankCount == 3)
        {
            result.handType = HandType.THREE_OF_A_KIND;
            result.matchedCodes = horizontalRankMatch;
        }
        else if (suitCount >= 5)
        {
            List<CodeColor.Rank> ranks = new List<CodeColor.Rank>();
            List<CodeColor.Suit> suits = new List<CodeColor.Suit>();
            foreach (CodePrefab c in horizontalSuitMatch)
            {
                ranks.Add(c.getColorComponent.getRank);
                suits.Add(c.getColorComponent.getSuit);
            }

            if (IsRoyalFlush(ranks, suits))
            {
                result.handType = HandType.ROYAL_FLUSH;
                result.isRainbow = true;
                result.matchedCodes = horizontalSuitMatch;
            }
            else if (IsStraight(ranks))
            {
                result.handType = HandType.STRAIGHT_FLUSH;
                result.isRainbow = true;
                result.matchedCodes = horizontalSuitMatch;
            }
            else
            {
                result.handType = HandType.FLUSH;
                result.matchedCodes = horizontalSuitMatch;
            }
        }
        else if (straightCount >= 5)
        {
            List<CodeColor.Rank> ranks = new List<CodeColor.Rank>();
            foreach (CodePrefab c in horizontalStraightMatch)
            {
                ranks.Add(c.getColorComponent.getRank);
            }
            if (IsStraight(ranks))
            {
                result.handType = HandType.STRAIGHT;
                result.matchedCodes = horizontalStraightMatch;
            }
        }
        else if (rankCount == 2)
        {
            result.handType = HandType.ONE_PAIR;
            result.matchedCodes = horizontalRankMatch;
        }

        if (result.matchedCodes.Count > 0)
        {
            result.matchCount = result.matchedCodes.Count;
            result.rank = currentRank;
            result.suit = currentSuit;
            result.centerX = x;
            result.centerY = y;
        }

        return result;
    }

    private MatchResult CheckVerticalMatch(int x, int y)
    {
        MatchResult result = new MatchResult();
        result.matchedCodes = new List<CodePrefab>();
        result.handType = HandType.HIGH_CARD;
        result.isRainbow = false;
        result.isColumnClear = false;

        if (gridCodes[x, y].getCodeType == CodeType.EMPTY)
        {
            return result;
        }

        CodeColor.Rank currentRank = gridCodes[x, y].getColorComponent.getRank;
        CodeColor.Suit currentSuit = gridCodes[x, y].getColorComponent.getSuit;

        List<CodePrefab> verticalRankMatch = new List<CodePrefab>();
        List<CodePrefab> verticalSuitMatch = new List<CodePrefab>();
        List<CodePrefab> verticalStraightMatch = new List<CodePrefab>();

        verticalRankMatch.Add(gridCodes[x, y]);
        verticalSuitMatch.Add(gridCodes[x, y]);
        verticalStraightMatch.Add(gridCodes[x, y]);

        for (int i = y + 1; i < Grid_V; i++)
        {
            if (gridCodes[x, i].getCodeType == CodeType.EMPTY) break;

            CodeColor.Rank rank = gridCodes[x, i].getColorComponent.getRank;
            CodeColor.Suit suit = gridCodes[x, i].getColorComponent.getSuit;

            if (rank == currentRank)
            {
                verticalRankMatch.Add(gridCodes[x, i]);
            }

            if (suit == currentSuit)
            {
                verticalSuitMatch.Add(gridCodes[x, i]);
            }

            int lastRankValue = (int)verticalStraightMatch[verticalStraightMatch.Count - 1].getColorComponent.getRank;
            if ((int)rank == lastRankValue + 1)
            {
                verticalStraightMatch.Add(gridCodes[x, i]);
            }
            else if (rank != currentRank)
            {
                break;
            }
        }

        for (int i = y - 1; i >= 0; i--)
        {
            if (gridCodes[x, i].getCodeType == CodeType.EMPTY) break;

            CodeColor.Rank rank = gridCodes[x, i].getColorComponent.getRank;
            CodeColor.Suit suit = gridCodes[x, i].getColorComponent.getSuit;

            if (rank == currentRank)
            {
                verticalRankMatch.Add(gridCodes[x, i]);
            }

            if (suit == currentSuit)
            {
                verticalSuitMatch.Add(gridCodes[x, i]);
            }

            int firstRankValue = (int)verticalStraightMatch[0].getColorComponent.getRank;
            if ((int)rank == firstRankValue - 1)
            {
                verticalStraightMatch.Insert(0, gridCodes[x, i]);
            }
            else if (rank != currentRank)
            {
                break;
            }
        }

        int rankCount = verticalRankMatch.Count;
        int suitCount = verticalSuitMatch.Count;
        int straightCount = verticalStraightMatch.Count;

        if (rankCount >= 5)
        {
            result.handType = HandType.FOUR_OF_A_KIND;
            result.isRainbow = true;
            result.matchedCodes = verticalRankMatch;
        }
        else if (rankCount == 4)
        {
            result.handType = HandType.FOUR_OF_A_KIND;
            result.isColumnClear = true;
            result.matchedCodes = verticalRankMatch;
        }
        else if (rankCount == 3)
        {
            result.handType = HandType.THREE_OF_A_KIND;
            result.matchedCodes = verticalRankMatch;
        }
        else if (suitCount >= 5)
        {
            List<CodeColor.Rank> ranks = new List<CodeColor.Rank>();
            List<CodeColor.Suit> suits = new List<CodeColor.Suit>();
            foreach (CodePrefab c in verticalSuitMatch)
            {
                ranks.Add(c.getColorComponent.getRank);
                suits.Add(c.getColorComponent.getSuit);
            }

            if (IsRoyalFlush(ranks, suits))
            {
                result.handType = HandType.ROYAL_FLUSH;
                result.isRainbow = true;
                result.matchedCodes = verticalSuitMatch;
            }
            else if (IsStraight(ranks))
            {
                result.handType = HandType.STRAIGHT_FLUSH;
                result.isRainbow = true;
                result.matchedCodes = verticalSuitMatch;
            }
            else
            {
                result.handType = HandType.FLUSH;
                result.matchedCodes = verticalSuitMatch;
            }
        }
        else if (straightCount >= 5)
        {
            List<CodeColor.Rank> ranks = new List<CodeColor.Rank>();
            foreach (CodePrefab c in verticalStraightMatch)
            {
                ranks.Add(c.getColorComponent.getRank);
            }
            if (IsStraight(ranks))
            {
                result.handType = HandType.STRAIGHT;
                result.matchedCodes = verticalStraightMatch;
            }
        }
        else if (rankCount == 2)
        {
            result.handType = HandType.ONE_PAIR;
            result.matchedCodes = verticalRankMatch;
        }

        if (result.matchedCodes.Count > 0)
        {
            result.matchCount = result.matchedCodes.Count;
            result.rank = currentRank;
            result.suit = currentSuit;
            result.centerX = x;
            result.centerY = y;
        }

        return result;
    }

    public MatchResult getMatchResult(CodePrefab code, int x, int y)
    {
        MatchResult result = new MatchResult();
        result.matchedCodes = new List<CodePrefab>();
        result.handType = HandType.HIGH_CARD;
        result.isRainbow = false;
        result.isColumnClear = false;

        if (code.getCodeType == CodeType.EMPTY)
        {
            return result;
        }

        MatchResult horizontalResult = CheckHorizontalMatch(x, y);
        MatchResult verticalResult = CheckVerticalMatch(x, y);

        if (horizontalResult.handType > verticalResult.handType)
        {
            result = horizontalResult;
        }
        else if (verticalResult.handType > HandType.HIGH_CARD)
        {
            result = verticalResult;
        }
        else if (horizontalResult.handType > HandType.HIGH_CARD)
        {
            result = horizontalResult;
        }

        if (horizontalResult.handType == verticalResult.handType && 
            horizontalResult.handType != HandType.HIGH_CARD && 
            verticalResult.handType != HandType.HIGH_CARD)
        {
            HashSet<CodePrefab> combined = new HashSet<CodePrefab>();
            foreach (CodePrefab c in horizontalResult.matchedCodes)
            {
                combined.Add(c);
            }
            foreach (CodePrefab c in verticalResult.matchedCodes)
            {
                combined.Add(c);
            }
            result.matchedCodes = new List<CodePrefab>(combined);
            result.matchCount = result.matchedCodes.Count;
        }

        if (result.handType >= HandType.THREE_OF_A_KIND || 
            result.handType == HandType.STRAIGHT || 
            result.handType == HandType.FLUSH)
        {
            if (result.matchCount >= 5)
            {
                result.isRainbow = true;
            }
            else if (result.matchCount == 4 && result.handType == HandType.FOUR_OF_A_KIND)
            {
                result.isColumnClear = true;
            }
        }

        return result;
    }

    private bool IsValidHandToClear(HandType handType)
    {
        if (handType == HandType.HIGH_CARD) return false;
        if (handType == HandType.ONE_PAIR) return false;
        
        return handType >= HandType.THREE_OF_A_KIND ||
               handType == HandType.STRAIGHT ||
               handType == HandType.FLUSH;
    }

    public List<CodePrefab> getMatch(CodePrefab code, int x, int y)
    {
        List<CodePrefab> codeMatch = new List<CodePrefab>();

        if (code.getCodeType == CodeType.EMPTY)
        {
            return codeMatch;
        }

        MatchResult result = getMatchResult(code, x, y);

        if (IsValidHandToClear(result.handType))
        {
            codeMatch = result.matchedCodes;
        }

        return codeMatch;
    }

    public void DownCode(CodePrefab sCode) {
        StartCode = sCode;
    }

    public void EnterCode(CodePrefab eCode) {
        EndCode = eCode;
    }

    //滑动手势判断
    public void UpCode() {
        if (GetComponent<SystemUI>().IsGame) {
            if (StartCode != null && EndCode != null)
            {
                int X = EndCode.getX - StartCode.getX;
                int Y = EndCode.getY - StartCode.getY;

                //横轴滑动
                if (Mathf.Abs(X) > Mathf.Abs(Y))
                {
                    //右滑
                    if (X > 0)
                    {
                        Debug.Log("向右滑动");
                        EndCode = gridCodes[StartCode.getX + 1, StartCode.getY];
                    }
                    //左滑
                    else if (X < 0)
                    {
                        Debug.Log("向左滑动");
                        EndCode = gridCodes[StartCode.getX - 1, StartCode.getY];
                    }
                }
                //纵轴滑动
                else if (Mathf.Abs(X) < Mathf.Abs(Y))
                {
                    if (Y > 0)
                    {
                        Debug.Log("向下滑动");
                        EndCode = gridCodes[StartCode.getX, StartCode.getY + 1];
                    }
                    else if (Y < 0)
                    {
                        Debug.Log("向上滑动");
                        EndCode = gridCodes[StartCode.getX, StartCode.getY - 1];
                    }
                }
                else
                {
                    EndCode = null;
                }
                StartCoroutine(MoveCode());

                StartCode = null;
                EndCode = null;
            }
        }

    }

    private IEnumerator MoveCode()
    {
        if (StartCode != null && EndCode != null)
        {
            List<CodePrefab> startCodeS = getMatch(StartCode, EndCode.getX, EndCode.getY);
            List<CodePrefab> endCodeS = getMatch(EndCode, StartCode.getX, StartCode.getY);
            if (startCodeS.Count > 0 || endCodeS.Count > 0)
            {
                int StartX = EndCode.getX;
                int StartY = EndCode.getY;
                int EndX = StartCode.getX;
                int EndY = StartCode.getY;
                //互换数组中的位置 
                gridCodes[StartX, StartY] = StartCode;
                gridCodes[EndX, EndY] = EndCode;

                //交换位置
                StartCode.getMoveComponent.MoveToPos(StartX, StartY, fillTime);
                EndCode.getMoveComponent.MoveToPos(EndX, EndY, fillTime);

                yield return new WaitForSeconds(fillTime);

                scoreManager(startCodeS.Count);
                scoreManager(endCodeS.Count);

                foreach (CodePrefab endC in endCodeS)
                {
                    SpawnNewPiece(endC.getX, endC.getY, CodeType.EMPTY);
                    endC.ClearCode();
                }
                foreach (CodePrefab startC in startCodeS)
                {
                    SpawnNewPiece(startC.getX, startC.getY, CodeType.EMPTY);
                    startC.ClearCode();
                }

                yield return new WaitForSeconds(fillTime * 2);

                //填充空的节点
                StartCoroutine(fillAll());
            }
            else
            {
                StartCode.getMoveComponent.MoveBackToPos(EndCode.getX, EndCode.getY, fillTime);
                EndCode.getMoveComponent.MoveBackToPos(StartCode.getX, StartCode.getY, fillTime);
            }

        }
    }
    //分数增加
    public void scoreManager(int CodeCount)
    {

        if (CodeCount == 4)
        {
            gameOverComponent.addScore(8);
            gameOverComponent.addTime(5);
            SystemUIComponent.playScore(fow);

        }
        else if (CodeCount == 5)
        {
            gameOverComponent.addScore(15);
            gameOverComponent.addTime(6);
            SystemUIComponent.playScore(five);
        }
        else if (CodeCount > 5)
        {
            gameOverComponent.addScore((int)(CodeCount*2.5f));
            gameOverComponent.addTime(15);
        }
        else {
            gameOverComponent.addScore(3);
        }
    }
}
