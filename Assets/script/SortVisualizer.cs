using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SortingVisualizer : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_InputField inputField;
    public TMP_Dropdown algorithmDropdown;
    public Button generateButton;
    public Button startButton;
    public Button pauseButton;
    public Slider speedSlider;
    public TextMeshProUGUI statusText;
    public TimerManager timerManager;

    [Header("Bar Settings")]
    public GameObject barPrefab;
    public float barWidth = 0.5f;
    public float spacing = 0.1f;
    public float maxHeight = 10f;

    [Header("Colors")]
    public Color normalColor = new Color(0.2f, 0.6f, 1f);
    public Color compareColor = new Color(1f, 0.6f, 0.2f);
    public Color swapColor = new Color(1f, 0.2f, 0.2f);
    public Color sortedColor = new Color(0.2f, 1f, 0.5f);
    [SerializeField] private Color leftColor = new Color(0.4f, 0.7f, 1f);
    [SerializeField] private Color rightColor = new Color(1f, 0.6f, 0.4f);
    [SerializeField] private Color pivotColor = new Color(1f, 0f, 1f);
    
    private Color[] mergeSortColors = new Color[]
    {
        new Color(0.0f, 0.5f, 1.0f),
        new Color(1.0f, 0.8f, 0.0f),
        new Color(1.0f, 0.2f, 0.4f),
        new Color(0.2f, 1.0f, 0.3f),
        new Color(0.6f, 0.2f, 1.0f),
        new Color(1.0f, 0.5f, 0.0f),
        new Color(0.0f, 0.9f, 0.9f),
        new Color(1.0f, 0.4f, 0.8f)
    };

    private List<GameObject> bars = new List<GameObject>();
    private bool isSorting = false;
    private bool isPaused = false;
    private float speed = 1f;

    private float cachedStartX = 0f;
    private int cachedCount = 0;

    private void Start()
    {
        generateButton.onClick.AddListener(GenerateBars);
        startButton.onClick.AddListener(StartSorting);
        pauseButton.onClick.AddListener(TogglePause);
        speedSlider.onValueChanged.AddListener(SetSpeed);

        speedSlider.minValue = 0.1f;
        speedSlider.maxValue = 10f;
        speedSlider.value = 1f;

        if (timerManager != null)
            timerManager.ResetTimer();
    }

    void SetSpeed(float v)
    {
        speed = v;
    }

    void TogglePause()
    {
        if (!isSorting) return;
        isPaused = !isPaused;
        pauseButton.GetComponentInChildren<TextMeshProUGUI>().text = isPaused ? " Tiep tuc" : " Dung";
        statusText.text = isPaused ? " Tam dung" : "";
    }

    float GetXPos(int index)
    {
        float step = barWidth + spacing;
        return cachedStartX + index * step;
    }

    public void GenerateBars()
    {
        StopAllCoroutines();
        isSorting = false;
        isPaused = false;
        statusText.text = "";

        if (timerManager != null)
            timerManager.ResetTimer();

        foreach (Transform t in transform) Destroy(t.gameObject);
        bars.Clear();

        if (!int.TryParse(inputField.text, out int n) || n <= 0)
        {
            Debug.LogWarning("Nhap so luong hop le!");
            return;
        }

        cachedCount = n;
        float step = barWidth + spacing;
        float totalWidth = n * step;
        cachedStartX = -(totalWidth - step) / 2f;

        for (int i = 0; i < n; i++)
        {
            GameObject bar = Instantiate(barPrefab, transform);
            float h = Random.Range(1f, maxHeight);
            bar.transform.localScale = new Vector3(barWidth, h, 1f);
            float x = GetXPos(i);
            float y = h / 2f;
            bar.transform.localPosition = new Vector3(x, y, 0f);

            var sr = bar.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = normalColor;

            bars.Add(bar);
        }
    }

    void StartSorting()
    {
        if (isSorting) return;
        if (bars.Count == 0) return;
        isSorting = true;
        isPaused = false;
        statusText.text = "Bat dau...";

        if (timerManager != null)
            timerManager.StartTimer();

        int choice = algorithmDropdown.value;
        switch (choice)
        {
            case 0: StartCoroutine(BubbleSort()); break;
            case 1: StartCoroutine(SelectionSort()); break;
            case 2: StartCoroutine(InsertionSort()); break;
            case 3: StartCoroutine(QuickSortComplete()); break;
            case 4: StartCoroutine(RunMergeSort()); break;
            default: StartCoroutine(BubbleSort()); break;
        }
    }

    IEnumerator WaitShort()
    {
        while (isPaused) yield return null;
        float wait = Mathf.Clamp(0.05f / speed, 0.001f, 0.5f);
        yield return new WaitForSeconds(wait);
    }

    IEnumerator BubbleSort()
    {
        statusText.text = "Bubble Sort - Bat dau...";
        int n = bars.Count;
        
        for (int i = 0; i < n - 1; i++)
        {
            statusText.text = "Vong " + (i + 1) + "/" + (n - 1) + ": Day phan tu lon nhat ve cuoi";
            
            for (int j = 0; j < n - i - 1; j++)
            {
                var sr1 = bars[j].GetComponent<SpriteRenderer>();
                var sr2 = bars[j + 1].GetComponent<SpriteRenderer>();
                
                statusText.text = "So sanh [" + j + "] va [" + (j + 1) + "]";
                if (sr1) sr1.color = compareColor;
                if (sr2) sr2.color = compareColor;

                yield return WaitShort();

                float h1 = bars[j].transform.localScale.y;
                float h2 = bars[j + 1].transform.localScale.y;
                
                if (h1 > h2)
                {
                    statusText.text = "Hoan doi [" + j + "] <-> [" + (j + 1) + "]";
                    if (sr1) sr1.color = swapColor;
                    if (sr2) sr2.color = swapColor;
                    yield return StartCoroutine(SwapByIndex(j, j + 1));
                }

                if (sr1) sr1.color = normalColor;
                if (sr2) sr2.color = normalColor;
            }
            
            var sr = bars[n - i - 1].GetComponent<SpriteRenderer>();
            if (sr) sr.color = sortedColor;
            statusText.text = "Phan tu [" + (n - i - 1) + "] da ve dung vi tri";
            yield return WaitShort();
        }
        
        var sr0 = bars[0].GetComponent<SpriteRenderer>();
        if (sr0) sr0.color = sortedColor;

        if (timerManager != null)
            timerManager.StopTimer();

        statusText.text = "Bubble Sort - Hoan tat!";
        isSorting = false;
    }

    IEnumerator SelectionSort()
    {
        statusText.text = "Selection Sort - Bat dau...";
        int n = bars.Count;
        
        for (int i = 0; i < n - 1; i++)
        {
            statusText.text = "Vong " + (i + 1) + "/" + (n - 1) + ": Tim phan tu nho nhat tu [" + i + ".." + (n - 1) + "]";
            
            int min = i;
            var srMin = bars[min].GetComponent<SpriteRenderer>();
            if (srMin) srMin.color = compareColor;

            for (int j = i + 1; j < n; j++)
            {
                var srj = bars[j].GetComponent<SpriteRenderer>();
                
                statusText.text = "So sanh [" + j + "] voi min hien tai [" + min + "]";
                if (srj) srj.color = compareColor;
                yield return WaitShort();

                if (bars[j].transform.localScale.y < bars[min].transform.localScale.y)
                {
                    statusText.text = "Tim thay min moi tai [" + j + "]";
                    if (srMin) srMin.color = normalColor;
                    min = j;
                    srMin = bars[min].GetComponent<SpriteRenderer>();
                    if (srMin) srMin.color = swapColor;
                }
                else
                {
                    if (srj) srj.color = normalColor;
                }
            }

            if (min != i)
            {
                statusText.text = "Dua min [" + min + "] ve vi tri [" + i + "]";
                yield return StartCoroutine(SwapByIndex(i, min));
            }

            var sri = bars[i].GetComponent<SpriteRenderer>();
            if (sri) sri.color = sortedColor;
            statusText.text = "Phan tu [" + i + "] da ve dung vi tri";
            yield return WaitShort();
        }

        var srLast = bars[n - 1].GetComponent<SpriteRenderer>();
        if (srLast) srLast.color = sortedColor;

        if (timerManager != null)
            timerManager.StopTimer();

        statusText.text = "Selection Sort - Hoan tat!";
        isSorting = false;
    }

    IEnumerator InsertionSort()
    {
        statusText.text = "Insertion Sort - Bat dau...";
        int n = bars.Count;

        for (int i = 1; i < n; i++)
        {
            GameObject keyBar = bars[i];
            float keyHeight = keyBar.transform.localScale.y;
            var srKey = keyBar.GetComponent<SpriteRenderer>();
            
            statusText.text = "Chon key = [" + i + "], chen vao vung da sorted [0.." + (i - 1) + "]";
            if (srKey) srKey.color = swapColor;
            yield return WaitShort();

            int j = i - 1;

            while (j >= 0 && bars[j].transform.localScale.y > keyHeight)
            {
                var srJ = bars[j].GetComponent<SpriteRenderer>();
                
                statusText.text = "Dich [" + j + "] sang phai de tao cho cho key";
                if (srJ) srJ.color = compareColor;

                yield return WaitShort();

                yield return StartCoroutine(SwapByIndex(j, j + 1));
                j--;

                if (srJ) srJ.color = normalColor;
            }

            statusText.text = "Chen key vao vi tri [" + (j + 1) + "]";
            var srPlaced = bars[j + 1].GetComponent<SpriteRenderer>();
            if (srPlaced) srPlaced.color = sortedColor;

            if (srKey) srKey.color = normalColor;
            yield return WaitShort();
        }

        foreach (var b in bars)
        {
            var sr = b.GetComponent<SpriteRenderer>();
            if (sr) sr.color = sortedColor;
        }

        if (timerManager != null)
            timerManager.StopTimer();

        statusText.text = "Insertion Sort - Hoan tat!";
        isSorting = false;
    }

    IEnumerator QuickSortComplete()
    {
        statusText.text = "Quick Sort - Bat dau...";
        yield return StartCoroutine(QuickSort(0, bars.Count - 1));
        
        if (timerManager != null)
            timerManager.StopTimer();
        
        statusText.text = "Quick Sort - Hoan tat!";
        isSorting = false;
    }

    IEnumerator QuickSort(int low, int high)
    {
        if (low < high)
        {
            int pivotIndex = 0;

            statusText.text = "Phan hoach [" + low + ".." + high + "]";
            yield return StartCoroutine(Partition(low, high, index => pivotIndex = index));

            statusText.text = "Trai[" + low + ".." + (pivotIndex - 1) + "] | Pivot[" + pivotIndex + "] | Phai[" + (pivotIndex + 1) + ".." + high + "]";

            for (int k = low; k < pivotIndex; k++)
            {
                var sr = bars[k].GetComponent<SpriteRenderer>();
                if (sr && sr.color != sortedColor) sr.color = leftColor;
            }

            for (int k = pivotIndex + 1; k <= high; k++)
            {
                var sr = bars[k].GetComponent<SpriteRenderer>();
                if (sr && sr.color != sortedColor) sr.color = rightColor;
            }

            yield return WaitShort();
            yield return WaitShort();

            statusText.text = "Xu ly phan vung trai [" + low + ".." + (pivotIndex - 1) + "]";
            yield return StartCoroutine(QuickSort(low, pivotIndex - 1));
            
            statusText.text = "Xu ly phan vung phai [" + (pivotIndex + 1) + ".." + high + "]";
            yield return StartCoroutine(QuickSort(pivotIndex + 1, high));

            for (int k = low; k <= high; k++)
            {
                var sr = bars[k].GetComponent<SpriteRenderer>();
                if (sr) sr.color = sortedColor;
            }
        }
        else if (low == high)
        {
            var sr = bars[low].GetComponent<SpriteRenderer>();
            if (sr) sr.color = sortedColor;
        }
    }

    IEnumerator Partition(int low, int high, System.Action<int> callback)
    {
        GameObject pivotBar = bars[high];
        float pivotHeight = pivotBar.transform.localScale.y;
        var srPivot = pivotBar.GetComponent<SpriteRenderer>();
        if (srPivot) srPivot.color = pivotColor;

        statusText.text = "Chon pivot = [" + high + "] (mau tim)";
        yield return WaitShort();
        yield return WaitShort();

        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            float currentHeight = bars[j].transform.localScale.y;
            var srJ = bars[j].GetComponent<SpriteRenderer>();

            statusText.text = "So sanh [" + j + "] voi pivot";
            if (srJ) srJ.color = compareColor;
            yield return WaitShort();

            if (currentHeight < pivotHeight)
            {
                i++;

                if (i != j)
                {
                    statusText.text = "Swap [" + i + "] <-> [" + j + "] (nho hon pivot)";
                    var srI = bars[i].GetComponent<SpriteRenderer>();
                    if (srI) srI.color = swapColor;
                    if (srJ) srJ.color = swapColor;

                    yield return StartCoroutine(SwapByIndex(i, j));
                }

                var srLeft = bars[i].GetComponent<SpriteRenderer>();
                if (srLeft) srLeft.color = leftColor;
            }
            else
            {
                if (srJ) srJ.color = rightColor;
            }

            if (srPivot) srPivot.color = pivotColor;
            yield return WaitShort();
        }

        int pivotFinalPos = i + 1;

        statusText.text = "Dua pivot ve vi tri [" + pivotFinalPos + "]";
        if (srPivot) srPivot.color = pivotColor;
        yield return StartCoroutine(SwapByIndex(pivotFinalPos, high));

        var srFinal = bars[pivotFinalPos].GetComponent<SpriteRenderer>();
        if (srFinal) srFinal.color = sortedColor;

        statusText.text = "Pivot [" + pivotFinalPos + "] da ve dung vi tri";
        yield return WaitShort();
        yield return WaitShort();
        callback(pivotFinalPos);
    }

    IEnumerator RunMergeSort()
    {
        statusText.text = "Merge Sort - Bat dau...";

        yield return StartCoroutine(MergeSort(0, bars.Count - 1, 0));

        if (timerManager != null)
            timerManager.StopTimer();

        foreach (var b in bars)
        {
            var sr = b.GetComponent<SpriteRenderer>();
            if (sr) sr.color = sortedColor;
        }

        statusText.text = "Merge Sort - Hoan tat!";
        isSorting = false;
    }

    IEnumerator MergeSort(int left, int right, int depth)
    {
        if (left >= right)
            yield break;

        int mid = (left + right) / 2;

        Color currentColor = mergeSortColors[depth % mergeSortColors.Length];
        
        statusText.text = "Level " + depth + ": Chia [" + left + ".." + right + "] -> [" + left + ".." + mid + "] | [" + (mid + 1) + ".." + right + "]";
        
        for (int k = left; k <= right; k++)
        {
            var sr = bars[k].GetComponent<SpriteRenderer>();
            if (sr) sr.color = currentColor;
        }
        
        yield return WaitShort();
        yield return WaitShort();

        Color leftSplitColor = Color.Lerp(currentColor, Color.white, 0.4f);
        Color rightSplitColor = Color.Lerp(currentColor, Color.black, 0.3f);
        
        statusText.text = "Level " + depth + ": TRAI[" + left + ".." + mid + "] (sang) | PHAI[" + (mid + 1) + ".." + right + "] (toi)";
        
        for (int i = left; i <= mid; i++)
        {
            var sr = bars[i].GetComponent<SpriteRenderer>();
            if (sr) sr.color = leftSplitColor;
        }
        for (int i = mid + 1; i <= right; i++)
        {
            var sr = bars[i].GetComponent<SpriteRenderer>();
            if (sr) sr.color = rightSplitColor;
        }
        
        yield return WaitShort();
        yield return WaitShort();
        yield return WaitShort();

        statusText.text = "Level " + (depth + 1) + ": Sap xep nua TRAI [" + left + ".." + mid + "]";
        yield return StartCoroutine(MergeSort(left, mid, depth + 1));

        statusText.text = "Level " + (depth + 1) + ": Sap xep nua PHAI [" + (mid + 1) + ".." + right + "]";
        yield return StartCoroutine(MergeSort(mid + 1, right, depth + 1));

        statusText.text = "Level " + depth + ": Gop TRAI[" + left + ".." + mid + "] + PHAI[" + (mid + 1) + ".." + right + "]";
        
        for (int i = left; i <= mid; i++)
        {
            var sr = bars[i].GetComponent<SpriteRenderer>();
            if (sr) sr.color = leftSplitColor;
        }
        for (int i = mid + 1; i <= right; i++)
        {
            var sr = bars[i].GetComponent<SpriteRenderer>();
            if (sr) sr.color = rightSplitColor;
        }
        
        yield return WaitShort();
        yield return WaitShort();

        yield return StartCoroutine(Merge(left, mid, right));

        statusText.text = "Level " + depth + ": Hoan thanh vung [" + left + ".." + right + "]";
        for (int k = left; k <= right; k++)
        {
            var sr = bars[k].GetComponent<SpriteRenderer>();
            if (sr) sr.color = sortedColor;
        }
        yield return WaitShort();
    }

    IEnumerator Merge(int left, int mid, int right)
    {
        int i = left;
        int j = mid + 1;
        List<GameObject> temp = new List<GameObject>();

        while (i <= mid && j <= right)
        {
            var srI = bars[i].GetComponent<SpriteRenderer>();
            var srJ = bars[j].GetComponent<SpriteRenderer>();
            if (srI) srI.color = compareColor;
            if (srJ) srJ.color = compareColor;

            yield return WaitShort();

            if (bars[i].transform.localScale.y <= bars[j].transform.localScale.y)
            {
                temp.Add(bars[i]);
                if (srI) srI.color = sortedColor;
                i++;
            }
            else
            {
                temp.Add(bars[j]);
                if (srJ) srJ.color = sortedColor;
                j++;
            }
        }

        while (i <= mid)
        {
            temp.Add(bars[i]);
            var sr = bars[i].GetComponent<SpriteRenderer>();
            if (sr) sr.color = sortedColor;
            i++;
        }
        while (j <= right)
        {
            temp.Add(bars[j]);
            var sr = bars[j].GetComponent<SpriteRenderer>();
            if (sr) sr.color = sortedColor;
            j++;
        }

        for (int k = 0; k < temp.Count; k++)
        {
            bars[left + k] = temp[k];
            Vector3 pos = new Vector3(GetXPos(left + k), temp[k].transform.localScale.y / 2f, 0f);
            StartCoroutine(MoveTo(temp[k], pos));
            yield return WaitShort();
        }
    }

    IEnumerator MoveTo(GameObject bar, Vector3 target)
    {
        Vector3 start = bar.transform.localPosition;
        float t = 0f;
        float duration = Mathf.Clamp(0.3f / speed, 0.01f, 2f);

        while (t < 1f)
        {
            if (!isPaused)
            {
                t += Time.deltaTime / duration;
                bar.transform.localPosition = Vector3.Lerp(start, target, Mathf.SmoothStep(0, 1, t));
            }
            yield return null;
        }

        bar.transform.localPosition = target;
    }

    IEnumerator SwapByIndex(int i, int j)
    {
        GameObject A = bars[i];
        GameObject B = bars[j];

        Vector3 startA = A.transform.localPosition;
        Vector3 startB = B.transform.localPosition;

        Vector3 tgtA = new Vector3(startB.x, A.transform.localScale.y / 2f, startA.z);
        Vector3 tgtB = new Vector3(startA.x, B.transform.localScale.y / 2f, startB.z);

        float liftHeight = 2f;
        Vector3 liftA = new Vector3(startA.x, startA.y + liftHeight, startA.z);
        Vector3 liftB = new Vector3(startB.x, startB.y + liftHeight, startB.z);

        float t = 0f;
        float duration = Mathf.Clamp(0.25f / speed, 0.01f, 2f);

        while (t < 1f)
        {
            if (!isPaused)
            {
                t += Time.deltaTime / duration;
                float s = Mathf.SmoothStep(0f, 1f, t);

                if (s < 0.33f)
                {
                    float lift = s / 0.33f;
                    A.transform.localPosition = Vector3.Lerp(startA, liftA, lift);
                    B.transform.localPosition = Vector3.Lerp(startB, liftB, lift);
                }
                else if (s < 0.67f)
                {
                    float move = (s - 0.33f) / 0.34f;
                    Vector3 midA = new Vector3(Mathf.Lerp(liftA.x, liftB.x, move), liftA.y, liftA.z);
                    Vector3 midB = new Vector3(Mathf.Lerp(liftB.x, liftA.x, move), liftB.y, liftB.z);
                    A.transform.localPosition = midA;
                    B.transform.localPosition = midB;
                }
                else
                {
                    float drop = (s - 0.67f) / 0.33f;
                    Vector3 dropA = new Vector3(tgtA.x, liftA.y, tgtA.z);
                    Vector3 dropB = new Vector3(tgtB.x, liftB.y, tgtB.z);
                    A.transform.localPosition = Vector3.Lerp(dropA, tgtA, drop);
                    B.transform.localPosition = Vector3.Lerp(dropB, tgtB, drop);
                }
            }
            yield return null;
        }

        A.transform.localPosition = tgtA;
        B.transform.localPosition = tgtB;
        bars[i] = B;
        bars[j] = A;
    }
}