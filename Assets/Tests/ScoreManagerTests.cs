using NUnit.Framework;
using UnityEngine;
using System.Reflection;

public class ScoreManagerTests
{
    private GameObject scoreObject;
    private ScoreManager scoreManager;

    //runs before every single test case
    [SetUp]
    public void ResetState()
    {
        //resets singleton 
        typeof(ScoreManager)
            .GetProperty("Instance")
            .GetSetMethod(true)
            .Invoke(null, new object[] { null });
    }
    /* 
    This tests the Awake method's if statement 
    If the Singleton is null, then the current ScoreManager should become the Singleton instance
    */
    [Test]
    public void Awake_NullInstance_SetsCurrentInstance()
    {
        //creates new GameObject and attaches scoreManager script to it
        scoreObject = new GameObject();
        scoreManager = scoreObject.AddComponent<ScoreManager>();

        //gets information from ScoreManager class
        typeof(ScoreManager)
        //calls private Awake method
            .GetMethod("Awake", BindingFlags.NonPublic | BindingFlags.Instance)
        //runs scoreManager with no arguments  
            .Invoke(scoreManager, null);

        //Checks that the current ScoreManger is the Singleton instance
        Assert.AreSame(scoreManager, ScoreManager.Instance);
    }

    /* 
    This tests the LosePoints method with the initial score value
    */
    [Test]

    public void LosePoints_InitialScore_DecreaseScoreBy10()
    {

        //creates new GameObject and attaches scoreManager script to it
        scoreObject = new GameObject();
        scoreManager = scoreObject.AddComponent<ScoreManager>();

        //runs LosePoints method
        scoreManager.LosePoints();

        //Checks that the score is equal to the expected score
        Assert.AreEqual(90, scoreManager.GetScore());

    }

    /* 
    This tests the GainPoints method with the initial score value
    */
    [Test]

    public void GainPoints_InitialScore_IncreasesScoreBy10()
    {

        //creates new GameObject and attaches scoreManager script to it
        scoreObject = new GameObject();
        scoreManager = scoreObject.AddComponent<ScoreManager>();

        //runs GainPoints method
        scoreManager.GainPoints();

        //Checks that the score is equal to the expected score
        Assert.AreEqual(110, scoreManager.GetScore());

    }

    /* 
    This tests how the LosePoints method handles a negative score
    */
    [Test]
    public void LosePoints_NegScore_SetScoreToZero(){
        //creates new GameObject and attaches scoreManager script to it
        scoreObject = new GameObject();
        scoreManager = scoreObject.AddComponent<ScoreManager>();

        //runs LosePoints method 11 times
        for (int i = 0 ; i < 11; i++){
            scoreManager.LosePoints();
        }

        //Checks that the score is equal to the expected score
        Assert.AreEqual(0, scoreManager.GetScore());

    }



    //runs after every single test case
    [TearDown]
    public void CleanUp()
    {
        if (scoreObject != null)
        {
            //destorys GameObjects created in tests
            Object.DestroyImmediate(scoreObject);
        }

        //resets singleton
        typeof(ScoreManager)
            .GetProperty("Instance")
            .GetSetMethod(true)
            .Invoke(null, new object[] { null });
    }
}