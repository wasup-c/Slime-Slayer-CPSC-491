
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class EnemyHealthTests
{
    private GameObject enemyObject;
    private EnemyHealth enemyHealth;
    private GameObject deathEffectTemplate;

    private const string EffectName = "EnemyHealthTestDeathEffect";

    [SetUp]
    public void SetUp()
    {
        enemyObject = new GameObject("TestEnemy");
        enemyHealth = enemyObject.AddComponent<EnemyHealth>();
    }

    [TearDown]
    public void TearDown()
    {
        // Clean up effects created during the duplicate-death test.
        foreach (GameObject obj in
                 Object.FindObjectsByType<GameObject>())
        {
            if (obj.name == EffectName + "(Clone)")
                Object.Destroy(obj);
        }

        if (deathEffectTemplate != null)
            Object.Destroy(deathEffectTemplate);

        if (enemyObject != null)
            Object.Destroy(enemyObject);
    }

    private T GetPrivateField<T>(string fieldName)
    {
        FieldInfo field = typeof(EnemyHealth).GetField(
            fieldName,
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        Assert.IsNotNull(field, $"Missing field: {fieldName}");
        return (T)field.GetValue(enemyHealth);
    }

    private int CurrentHealth => GetPrivateField<int>("health");
    private bool IsDead => GetPrivateField<bool>("isDead");

    [UnityTest]
    public IEnumerator NonLethalDamage_ReducesHealthWithoutDeath()
    {
        enemyHealth.TakeDamage(25);

        Assert.AreEqual(75, CurrentHealth);
        Assert.IsFalse(IsDead);

        yield return null;

        Assert.IsFalse(enemyObject == null);
    }

    [UnityTest]
    public IEnumerator ExactlyLethalDamage_KillsEnemy()
    {
        enemyHealth.TakeDamage(100);

        Assert.AreEqual(0, CurrentHealth);
        Assert.IsTrue(IsDead);

        yield return null;

        Assert.IsTrue(enemyObject == null);
    }

    [UnityTest]
    public IEnumerator OverkillDamage_ClampsHealthAndKillsEnemy()
    {
        enemyHealth.TakeDamage(150);

        Assert.AreEqual(0, CurrentHealth);
        Assert.IsTrue(IsDead);

        yield return null;

        Assert.IsTrue(enemyObject == null);
    }

    [UnityTest]
    public IEnumerator NonPositiveDamage_IsIgnored()
    {
        enemyHealth.TakeDamage(0);
        enemyHealth.TakeDamage(-10);

        Assert.AreEqual(100, CurrentHealth);
        Assert.IsFalse(IsDead);

        yield return null;

        Assert.IsFalse(enemyObject == null);
    }

    [UnityTest]
    public IEnumerator RepeatedLethalDamage_TriggersDeathEffectOnce()
    {
        deathEffectTemplate = new GameObject(EffectName);

        FieldInfo effectField = typeof(EnemyHealth).GetField(
            "deathEffectPrefab",
            BindingFlags.Instance | BindingFlags.NonPublic
        );

        Assert.IsNotNull(effectField);
        effectField.SetValue(enemyHealth, deathEffectTemplate);

        enemyHealth.TakeDamage(100);
        enemyHealth.TakeDamage(100);

        int effectCount = 0;

        foreach (GameObject obj in
                 Object.FindObjectsByType<GameObject>())
        {
            if (obj.name == EffectName + "(Clone)")
                effectCount++;
        }

        Assert.AreEqual(1, effectCount);
        Assert.AreEqual(0, CurrentHealth);
        Assert.IsTrue(IsDead);

        yield return null;

        Assert.IsTrue(enemyObject == null);
    }
}
