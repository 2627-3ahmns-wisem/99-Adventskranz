using System;
using System.Globalization;
using UnityEngine;
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

public sealed class Adventkranz : MonoBehaviour
{
    private const string TestDateFormat = "yyyy-MM-dd";
    private const float DateCheckInterval = 1f;

    private const float MinCameraSize = 3.35f;
    private const float CameraWidthFactor = 3.40f;

    private const float FlickerAmount = 0.09f;
    private const float FlickerSpeed = 9f;
    private const float FlickerPhasePerFlame = 2f;

    private const float ReferenceWidth = 720f;
    private const float ReferenceHeight = 500f;
    private const float TitleFontSize = 37f;
    private const float StatusFontSize = 20f;
    private static readonly Color32 TitleColor = new Color32(255, 234, 195, 255);
    private static readonly Color32 StatusColor = new Color32(223, 236, 227, 255);

    [SerializeField, Tooltip("Leer lassen für das echte Datum. Zum Testen z. B. 2026-12-13 eingeben.")]
    private string testDatum = "";

    [SerializeField] private Camera sceneCamera;
    [SerializeField] private GameObject[] flames;

    private DateTime activeDate;
    private float nextDateCheck;
    private string status;
    private GUIStyle titleStyle;
    private GUIStyle statusStyle;

#if UNITY_WEBGL && !UNITY_EDITOR
    // Liefert das lokale Browser-Datum als JJJJMMTT, siehe Plugins/WebGL/AdventBrowserDate.jslib.
    [DllImport("__Internal")]
    private static extern int AdventGetLocalDate();
#endif

    private void Start()
    {
        RefreshDate();
    }

    private void Update()
    {
        FitCameraToScreen();

        if (Time.unscaledTime >= nextDateCheck)
        {
            nextDateCheck = Time.unscaledTime + DateCheckInterval;
            RefreshDate();
        }

        AnimateFlames();
    }

    private void OnGUI()
    {
        EnsureGuiStyles();

        float scale = Mathf.Min(Screen.width / ReferenceWidth, Screen.height / ReferenceHeight);
        titleStyle.fontSize = Mathf.RoundToInt(TitleFontSize * scale);
        statusStyle.fontSize = Mathf.RoundToInt(StatusFontSize * scale);

        GUI.Label(new Rect(0, 13f * scale, Screen.width, 63f * scale), "Adventkranz", titleStyle);
        GUI.Label(new Rect(0, Screen.height - 65f * scale, Screen.width, 50f * scale), status, statusStyle);
    }

    private void FitCameraToScreen()
    {
        sceneCamera.orthographicSize = Mathf.Max(MinCameraSize, CameraWidthFactor / sceneCamera.aspect);
    }

    private void AnimateFlames()
    {
        for (int i = 0; i < flames.Length; i++)
        {
            if (!flames[i].activeSelf)
            {
                continue;
            }

            float flicker = 1f + FlickerAmount * Mathf.Sin(Time.unscaledTime * FlickerSpeed + i * FlickerPhasePerFlame);
            flames[i].transform.localScale = new Vector3(1f, flicker, 1f);
        }
    }

    private void RefreshDate()
    {
        DateTime date = ReadDate();
        if (date == activeDate)
        {
            return;
        }

        activeDate = date;
        int candleCount = AdventCalendar.CountCandles(date);
        LightCandles(candleCount);
        status = FormatStatus(date, candleCount);
    }

    private DateTime ReadDate()
    {
        if (DateTime.TryParseExact(testDatum, TestDateFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime testDate))
        {
            return testDate;
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        int packedDate = AdventGetLocalDate();
        return new DateTime(packedDate / 10000, packedDate / 100 % 100, packedDate % 100);
#else
        return DateTime.Today;
#endif
    }

    private void LightCandles(int candleCount)
    {
        for (int i = 0; i < flames.Length; i++)
        {
            flames[i].SetActive(i < candleCount);
        }
    }

    private static string FormatStatus(DateTime date, int candleCount)
    {
        string candleText = candleCount == 1 ? "1 Kerze brennt" : candleCount + " Kerzen brennen";
        return date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + "   ·   " + candleText;
    }

    private void EnsureGuiStyles()
    {
        if (titleStyle != null)
        {
            return;
        }

        titleStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontStyle = FontStyle.Bold
        };
        titleStyle.normal.textColor = TitleColor;

        statusStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        statusStyle.normal.textColor = StatusColor;
    }
}
