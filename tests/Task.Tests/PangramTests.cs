using Task.Core;

namespace Task.Tests;

public class PangramTests
{
    [Fact]
    public void Empty_sentence_is_not_a_pangram()
    {
        Assert.False(Pangram.IsPangram(string.Empty));
    }

    [Fact]
    public void Perfect_lower_case_is_a_pangram()
    {
        Assert.True(Pangram.IsPangram("abcdefghijklmnopqrstuvwxyz"));
    }

    [Fact]
    public void Only_lower_case_is_a_pangram()
    {
        Assert.True(Pangram.IsPangram("the quick brown fox jumps over the lazy dog"));
    }

    [Fact]
    public void Missing_the_letter_x_is_not_a_pangram()
    {
        Assert.False(Pangram.IsPangram("a quick movement of the enemy will jeopardize five gunboats"));
    }

    [Fact]
    public void Missing_the_letter_h_is_not_a_pangram()
    {
        Assert.False(Pangram.IsPangram("five boxing wizards jump quickly at it"));
    }

    [Fact]
    public void With_underscores_is_a_pangram()
    {
        Assert.True(Pangram.IsPangram("the_quick_brown_fox_jumps_over_the_lazy_dog"));
    }

    [Fact]
    public void With_numbers_is_a_pangram()
    {
        Assert.True(Pangram.IsPangram("the 1 quick brown fox jumps over the 2 lazy dogs"));
    }

    [Fact]
    public void Missing_letters_replaced_by_numbers_is_not_a_pangram()
    {
        Assert.False(Pangram.IsPangram("7h3 qu1ck brown fox jumps ov3r 7h3 lazy dog"));
    }

    [Fact]
    public void Mixed_case_and_punctuation_is_a_pangram()
    {
        Assert.True(Pangram.IsPangram("\"Five quacking Zephyrs jolt my wax bed.\""));
    }

    [Fact]
    public void Case_insensitive_duplicate_a_to_m_is_not_a_pangram()
    {
        Assert.False(Pangram.IsPangram("abcdefghijklm ABCDEFGHIJKLM"));
    }
}
