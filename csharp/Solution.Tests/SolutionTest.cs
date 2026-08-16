namespace Solution.Tests;

public class SolutionTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test, Description("It should work for basic tests")]
    public void SampleTest()
    {
        Assert.That(Kata.Remove("Hi!"), Is.EqualTo("Hi"));
        Assert.That(Kata.Remove("Hi!!!"), Is.EqualTo("Hi!!"));
        // Assert.That(Kata.Remove("!Hi"), Is.EqualTo("!Hi"));
        Assert.That(Kata.Remove("!Hi!"), Is.EqualTo("!Hi"));
        //Assert.That(Kata.Remove("Hi! Hi"), Is.EqualTo("Hi! Hi"));
        Assert.That(Kata.Remove("Hi"), Is.EqualTo("Hi"));
    }
}
