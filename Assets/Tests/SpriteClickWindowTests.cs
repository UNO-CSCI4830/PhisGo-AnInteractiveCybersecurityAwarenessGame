using NUnit.Framework;
using System.Reflection;
using UnityEngine;

// Tests SpriteClickWindow.OnMouseDown()
public class SpriteClickWindowTests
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

    // Call private instance methods like OnMouseDown during tests
    private static void InvokePrivateInstanceMethod(object target, string methodName)
    {
        var method = target.GetType().GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.NonPublic
        );
        method?.Invoke(target, null);
    }

    // Activates the assigned uiWindow on click
    [TestCase(false, TestName = "nominal value case: inactive window becomes active on click")]
    [TestCase(true, TestName = "boundary case: already active window stays active on click")]
    public void testOnMouseDown_AssignedWindow(bool initialActiveState)
    {
        var component = hostObj.AddComponent<SpriteClickWindow>();
        targetWindow.SetActive(initialActiveState);
        SetPrivateField(component, "uiWindow", targetWindow);

        InvokePrivateInstanceMethod(component, "OnMouseDown");

        Assert.IsTrue(targetWindow.activeSelf);
    }

    // Does not throw if uiWindow is null
    [Test]
    public void testOnMouseDown_NullWindowDoesNotThrow()
    {
        var component = hostObj.AddComponent<SpriteClickWindow>();
        SetPrivateField(component, "uiWindow", null);

        Assert.DoesNotThrow(() => InvokePrivateInstanceMethod(component, "OnMouseDown"));
    }
}
