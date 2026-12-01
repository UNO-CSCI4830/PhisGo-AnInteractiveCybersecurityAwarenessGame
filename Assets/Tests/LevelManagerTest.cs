using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TMPro;
using System.Reflection;

public class LevelManagerTest
{
    private GameObject testObject;
    private LevelManager levelManager;
    [SetUp]
    public void SetUp()
    {
        PropertyInfo instanceProperty = typeof(LevelManager).GetProperty("Instance");
        instanceProperty.GetSetMethod(true).Invoke(null, new object[] { null });
        testObject = new GameObject();
        levelManager = testObject.AddComponent<LevelManager>();
    }
    [Test]
    public void TestInitialLevel()
    {
        Assert.AreEqual(1, levelManager.getLevel());
    }
    [Test]
    public void TestLevelUp()
    {
        levelManager.LevelUp();
        Assert.AreEqual(2, levelManager.getLevel());
        levelManager.LevelUp();
        Assert.AreEqual(3, levelManager.getLevel());
    }
    [Test]
    public void TestSingletonInstance()
    {
        Assert.AreSame(levelManager, LevelManager.Instance);
    }
    [Test]
    public void TestStartDisplaysInitialLevel()
    {
        GameObject textObject = new GameObject();
        TextMeshProUGUI text = textObject.AddComponent<TextMeshProUGUI>();
        FieldInfo levelTextField = typeof(LevelManager).GetField("levelText", BindingFlags.NonPublic | BindingFlags.Instance);
        levelTextField.SetValue(levelManager, text);
        MethodInfo startMethod = typeof(LevelManager).GetMethod("Start", BindingFlags.NonPublic | BindingFlags.Instance);
        startMethod.Invoke(levelManager, null);
        Assert.AreEqual("Level: 1", text.text);
        Object.DestroyImmediate(textObject);
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(testObject);
        PropertyInfo instanceProperty = typeof(LevelManager).GetProperty("Instance");
        instanceProperty.GetSetMethod(true).Invoke(null, new object[] { null });
    }
}
