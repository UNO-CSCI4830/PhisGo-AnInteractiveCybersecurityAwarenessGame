using System.Reflection;
using NUnit.Framework;
using UnityEngine;

// Tests WindowCloser.CloseWindow()
public class WindowCloserTests
{
    private GameObject hostObj;
    private GameObject targetWindow;

    // Create temporary GameObjects before each test
    [SetUp]
    public void SetUp()
    {
        hostObj = new GameObject("TestHost");
        targetWindow = new GameObject("TestWindow");
    }

    // Clean up temporary GameObjects after each test
    [TearDown]
    public void TearDown()
    {
        if (targetWindow != null) Object.DestroyImmediate(targetWindow);
        if (hostObj != null) Object.DestroyImmediate(hostObj);
    }

    // Set private/SerializedField values during tests
    private static void SetPrivateField(object target, string fieldName, object value)
    {
        var field = target.GetType().GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic
        );
        field?.SetValue(target, value);
    }

    // Deactivates the assigned window when CloseWindow is called
    [TestCase(true, TestName = "nominal value case: active window becomes inactive on close")]
    [TestCase(false, TestName = "boundary case: already inactive window stays inactive on close")]
    public void testCloseWindow_AssignedWindow(bool initialActiveState)
    {
        var closer = hostObj.AddComponent<WindowCloser>();
        targetWindow.SetActive(initialActiveState);
        SetPrivateField(closer, "window", targetWindow);

        closer.CloseWindow();

        Assert.IsFalse(targetWindow.activeSelf);
    }

    // Does not throw if window is null
    [Test]
    public void testCloseWindow_NullWindowDoesNotThrow()
    {
        var closer = hostObj.AddComponent<WindowCloser>();
        SetPrivateField(closer, "window", null);

        Assert.DoesNotThrow(() => closer.CloseWindow());
    }
}