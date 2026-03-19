using FluentAssertions;
using Mailchk.Models;
using Xunit;

namespace Mailchk.Tests.Models;

public class BulkValidationResultTests
{
    // Helper to build a ValidationResult with just the fields we care about
    private static ValidationResult MakeResult(bool valid, bool disposable = false) =>
        new() { Valid = valid, Disposable = disposable };

    [Fact]
    public void BulkValidationResult_DefaultConstructor_ShouldInitializeProperties()
    {
        // Arrange & Act
        var result = new BulkValidationResult();

        // Assert — all counts are computed from the empty Results list
        result.Results.Should().NotBeNull().And.BeEmpty();
        result.Total.Should().Be(0);
        result.Valid.Should().Be(0);
        result.Invalid.Should().Be(0);
        result.Disposable.Should().Be(0);
    }

    [Fact]
    public void BulkValidationResult_ConstructorWithResults_ShouldComputeCounts()
    {
        // Arrange
        var validationResults = new List<ValidationResult>
        {
            new() { Email = "test1@example.com", Valid = true, Disposable = false },
            new() { Email = "test2@tempmail.com", Valid = false, Disposable = true }
        };

        // Act
        var result = new BulkValidationResult(validationResults);

        // Assert — counts are computed from the Results list
        result.Results.Should().HaveCount(2);
        result.Total.Should().Be(2);
        result.Valid.Should().Be(1);
        result.Invalid.Should().Be(1);
        result.Disposable.Should().Be(1);
    }

    [Fact]
    public void BulkValidationResult_ConstructorWithNullResults_ShouldCreateEmptyList()
    {
        // Arrange & Act
        var result = new BulkValidationResult(null!);

        // Assert
        result.Results.Should().NotBeNull().And.BeEmpty();
        result.Total.Should().Be(0);
    }

    [Fact]
    public void BulkValidationResult_CountsAreDerivedFromResults()
    {
        // Arrange — the actual API returns {"results": [...]} with no separate count fields.
        // The SDK computes Total/Valid/Invalid/Disposable from the Results list.
        var results = new List<ValidationResult>
        {
            MakeResult(valid: true,  disposable: false),
            MakeResult(valid: true,  disposable: false),
            MakeResult(valid: false, disposable: true),
            MakeResult(valid: false, disposable: false)
        };

        // Act
        var bulk = new BulkValidationResult(results);

        // Assert
        bulk.Total.Should().Be(4);
        bulk.Valid.Should().Be(2);
        bulk.Invalid.Should().Be(2);
        bulk.Disposable.Should().Be(1);
    }

    [Fact]
    public void GetValidPercentage_ShouldReturnCorrectPercentage()
    {
        // Arrange — 3 valid out of 4
        var results = new List<ValidationResult>
        {
            MakeResult(valid: true),
            MakeResult(valid: true),
            MakeResult(valid: true),
            MakeResult(valid: false)
        };
        var result = new BulkValidationResult(results);

        // Act & Assert
        result.GetValidPercentage().Should().BeApproximately(75.0, 0.01);
    }

    [Fact]
    public void GetValidPercentage_WhenTotalIsZero_ShouldReturnZero()
    {
        // Arrange
        var result = new BulkValidationResult();

        // Act & Assert
        result.GetValidPercentage().Should().Be(0.0);
    }

    [Fact]
    public void GetDisposablePercentage_ShouldReturnCorrectPercentage()
    {
        // Arrange — 1 disposable out of 4
        var results = new List<ValidationResult>
        {
            MakeResult(valid: true,  disposable: false),
            MakeResult(valid: true,  disposable: false),
            MakeResult(valid: true,  disposable: false),
            MakeResult(valid: false, disposable: true)
        };
        var result = new BulkValidationResult(results);

        // Act & Assert
        result.GetDisposablePercentage().Should().BeApproximately(25.0, 0.01);
    }

    [Fact]
    public void GetDisposablePercentage_WhenTotalIsZero_ShouldReturnZero()
    {
        // Arrange
        var result = new BulkValidationResult();

        // Act & Assert
        result.GetDisposablePercentage().Should().Be(0.0);
    }

    [Fact]
    public void ToString_ShouldReturnFormattedString()
    {
        // Arrange — 75 valid, 25 invalid, 10 disposable out of 100
        var results = new List<ValidationResult>();
        for (int i = 0; i < 75; i++) results.Add(MakeResult(valid: true));
        for (int i = 0; i < 10; i++) results.Add(MakeResult(valid: false, disposable: true));
        for (int i = 0; i < 15; i++) results.Add(MakeResult(valid: false));

        var result = new BulkValidationResult(results);

        // Act
        var toString = result.ToString();

        // Assert
        toString.Should().Contain("Total = 100");
        toString.Should().Contain("Valid = 75");
        toString.Should().Contain("Invalid = 25");
        toString.Should().Contain("Disposable = 10");
        toString.Should().Contain("ValidPercentage = 75.0%");
    }

    [Fact]
    public void BulkValidationResult_Results_ShouldBeSettable()
    {
        // Arrange
        var result = new BulkValidationResult();
        var validationResults = new List<ValidationResult>
        {
            new() { Email = "test@example.com", Valid = true }
        };

        // Act
        result.Results = validationResults;

        // Assert — computed counts reflect the new Results list
        result.Total.Should().Be(1);
        result.Valid.Should().Be(1);
        result.Invalid.Should().Be(0);
        result.Disposable.Should().Be(0);
        result.Results.Should().BeEquivalentTo(validationResults);
    }

    [Fact]
    public void BulkValidationResult_WithRealData_ShouldCalculateCorrectly()
    {
        // Arrange
        var validationResults = new List<ValidationResult>
        {
            new() { Email = "valid@gmail.com",   Valid = true,  Disposable = false },
            new() { Email = "valid2@company.com", Valid = true,  Disposable = false },
            new() { Email = "temp@tempmail.com",  Valid = false, Disposable = true  },
            new() { Email = "invalid@fake.xyz",   Valid = false, Disposable = false }
        };

        // Act
        var result = new BulkValidationResult(validationResults);

        // Assert
        result.Total.Should().Be(4);
        result.Valid.Should().Be(2);
        result.Invalid.Should().Be(2);
        result.Disposable.Should().Be(1);
        result.Results.Should().HaveCount(4);

        result.GetValidPercentage().Should().BeApproximately(50.0, 0.01);
        result.GetDisposablePercentage().Should().BeApproximately(25.0, 0.01);
    }

    [Fact]
    public void BulkValidationResult_EdgeCase_AllValid()
    {
        // Arrange
        var results = Enumerable.Range(0, 5).Select(_ => MakeResult(valid: true)).ToList();
        var result = new BulkValidationResult(results);

        // Assert
        result.Total.Should().Be(5);
        result.Valid.Should().Be(5);
        result.Invalid.Should().Be(0);
        result.Disposable.Should().Be(0);
        result.GetValidPercentage().Should().Be(100.0);
        result.GetDisposablePercentage().Should().Be(0.0);
    }

    [Fact]
    public void BulkValidationResult_EdgeCase_AllInvalid()
    {
        // Arrange — 2 disposable, 1 non-disposable invalid
        var results = new List<ValidationResult>
        {
            MakeResult(valid: false, disposable: true),
            MakeResult(valid: false, disposable: true),
            MakeResult(valid: false, disposable: false)
        };
        var result = new BulkValidationResult(results);

        // Assert
        result.Total.Should().Be(3);
        result.Valid.Should().Be(0);
        result.Invalid.Should().Be(3);
        result.Disposable.Should().Be(2);
        result.GetValidPercentage().Should().Be(0.0);
        result.GetDisposablePercentage().Should().BeApproximately(66.67, 0.01);
    }

    [Fact]
    public void BulkValidationResult_CountsUpdateWhenResultsChange()
    {
        // Arrange
        var result = new BulkValidationResult();
        result.Total.Should().Be(0);

        // Act — add results
        result.Results.Add(MakeResult(valid: true));
        result.Results.Add(MakeResult(valid: false, disposable: true));

        // Assert — computed counts reflect current Results list
        result.Total.Should().Be(2);
        result.Valid.Should().Be(1);
        result.Invalid.Should().Be(1);
        result.Disposable.Should().Be(1);
    }
}
