using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TMPro;
using System.Reflection;

public class InboxPreviewMakerTest
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject testObject;
    private InboxPreviewMaker previewMaker;
    private GameObject textObject;
    private TextMeshProUGUI inboxText;
    private FieldInfo textField;
    private FieldInfo numberField;
    private FieldInfo statusField;
    [SetUp]
    public void SetUp()
    {
        testObject = new GameObject();
        previewMaker = testObject.AddComponent<InboxPreviewMaker>();
        textObject = new GameObject("Test Text", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        inboxText = textObject.GetComponent<TextMeshProUGUI>();
        textField = typeof(InboxPreviewMaker).GetField("myInboxText", BindingFlags.NonPublic | BindingFlags.Instance);
        numberField = typeof(InboxPreviewMaker).GetField("previewNumber", BindingFlags.NonPublic | BindingFlags.Instance);
        statusField = typeof(GameData).GetField("emailStatus", BindingFlags.NonPublic | BindingFlags.Static);

        textField.SetValue(previewMaker, inboxText);
        numberField.SetValue(previewMaker, 0);

    }
    [Test]
    public void TestScamPreview()
    {
        int[] statuses = (int[])statusField.GetValue(null);
        statuses[0] = 0;
        typeof(InboxPreviewMaker).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(previewMaker, null);
        Assert.AreEqual("scam email 0", inboxText.text);

    }
    [Test]
    public void TestSafePreview()
    {
        int[] statuses = (int[])statusField.GetValue(null);
        statuses[0] = 1;
        typeof(InboxPreviewMaker).GetMethod("Update", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(previewMaker, null);
        Assert.AreEqual("safe email 0", inboxText.text);
    }
    [Test]
    public void TestNullTextObject()
    {
        textField.SetValue(previewMaker, null);
        Assert.DoesNotThrow(() => typeof(InboxPreviewMaker).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(previewMaker, null));
    }
    [Test]
    public void TestInvalidPreviewNumber()
    {
        numberField.SetValue(previewMaker, 10);
        Assert.DoesNotThrow(() => typeof(InboxPreviewMaker).GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(previewMaker, null));
    }
    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(testObject);
        Object.DestroyImmediate(textObject);
    }
}
