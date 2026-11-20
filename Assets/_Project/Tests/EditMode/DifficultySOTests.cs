using NUnit.Framework;
using UnityEngine;

public class DifficultySOTests
{
    private DifficultySO difficultySO;

    [SetUp]
    public void SetUp()
    {
        difficultySO = ScriptableObject.CreateInstance<DifficultySO>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(difficultySO);
    }

    [Test]
    public void StartsAtStartValues()
    {
        Assert.AreEqual(difficultySO.startSpeed, difficultySO.GetSpeed(0f), 0.001f);
        Assert.AreEqual(difficultySO.startSpawnInterval, difficultySO.GetSpawnInterval(0f), 0.001f);
    }

    [Test]
    public void ClampsAtMaxValues()
    {
        Assert.AreEqual(difficultySO.maxSpeed, difficultySO.GetSpeed(difficultySO.secondsToMax * 10f), 0.001f);
        Assert.AreEqual(difficultySO.minSpawnInterval, difficultySO.GetSpawnInterval(difficultySO.secondsToMax * 10f), 0.001f);
    }

    [Test]
    public void GetsHarderOverTime()
    {
        Assert.Greater(difficultySO.GetSpeed(30f), difficultySO.GetSpeed(10f));
        Assert.Less(difficultySO.GetSpawnInterval(30f), difficultySO.GetSpawnInterval(10f));
    }
}
