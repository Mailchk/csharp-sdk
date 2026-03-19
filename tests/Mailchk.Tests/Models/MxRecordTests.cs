using FluentAssertions;
using Mailchk.Models;
using Xunit;

namespace Mailchk.Tests.Models;

public class MxRecordTests
{
    [Fact]
    public void MxRecord_DefaultConstructor_ShouldInitializeProperties()
    {
        // Arrange & Act
        var record = new MxRecord();

        // Assert
        record.Exchange.Should().BeEmpty();
        record.Priority.Should().Be(0);
    }

    [Fact]
    public void MxRecord_ParameterizedConstructor_ShouldSetProperties()
    {
        // Arrange & Act
        var record = new MxRecord("mail.example.com", 10);

        // Assert
        record.Exchange.Should().Be("mail.example.com");
        record.Priority.Should().Be(10);
    }

    [Fact]
    public void MxRecord_ConstructorWithNull_ShouldHandleGracefully()
    {
        // Arrange & Act
        var record = new MxRecord(null!, 20);

        // Assert
        record.Exchange.Should().BeEmpty();
        record.Priority.Should().Be(20);
    }

    [Fact]
    public void MxRecord_Properties_ShouldBeSettable()
    {
        // Arrange
        var record = new MxRecord();

        // Act
        record.Exchange = "mx.company.org";
        record.Priority = 5;

        // Assert
        record.Exchange.Should().Be("mx.company.org");
        record.Priority.Should().Be(5);
    }

    [Fact]
    public void MxRecord_Equals_SameValues_ShouldReturnTrue()
    {
        // Arrange
        var record1 = new MxRecord("mail.example.com", 10);
        var record2 = new MxRecord("mail.example.com", 10);

        // Act & Assert
        record1.Equals(record2).Should().BeTrue();
        record1.Equals((object)record2).Should().BeTrue();
        (record1 == record2).Should().BeTrue();
        (record1 != record2).Should().BeFalse();
    }

    [Fact]
    public void MxRecord_Equals_DifferentExchange_ShouldReturnFalse()
    {
        // Arrange
        var record1 = new MxRecord("mail1.example.com", 10);
        var record2 = new MxRecord("mail2.example.com", 10);

        // Act & Assert
        record1.Equals(record2).Should().BeFalse();
        record1.Equals((object)record2).Should().BeFalse();
        (record1 == record2).Should().BeFalse();
        (record1 != record2).Should().BeTrue();
    }

    [Fact]
    public void MxRecord_Equals_DifferentPriority_ShouldReturnFalse()
    {
        // Arrange
        var record1 = new MxRecord("mail.example.com", 10);
        var record2 = new MxRecord("mail.example.com", 20);

        // Act & Assert
        record1.Equals(record2).Should().BeFalse();
        record1.Equals((object)record2).Should().BeFalse();
        (record1 == record2).Should().BeFalse();
        (record1 != record2).Should().BeTrue();
    }

    [Fact]
    public void MxRecord_Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var record = new MxRecord("mail.example.com", 10);

        // Act & Assert
        record.Equals(null).Should().BeFalse();
        object? nullObj = null;
        record!.Equals(nullObj).Should().BeFalse();
        bool equalsNull = record == null;
        equalsNull.Should().BeFalse();
        bool notEqualsNull = record != null;
        notEqualsNull.Should().BeTrue();
    }

    [Fact]
    public void MxRecord_Equals_SameInstance_ShouldReturnTrue()
    {
        // Arrange
        var record = new MxRecord("mail.example.com", 10);

        // Act & Assert
        record.Equals(record).Should().BeTrue();
        record.Equals((object)record).Should().BeTrue();
        var sameRef = record;
        (record == sameRef).Should().BeTrue();
        (record != sameRef).Should().BeFalse();
    }

    [Fact]
    public void MxRecord_Equals_DifferentType_ShouldReturnFalse()
    {
        // Arrange
        var record = new MxRecord("mail.example.com", 10);
        var notAnMxRecord = "not an MxRecord";

        // Act & Assert
        record.Equals(notAnMxRecord).Should().BeFalse();
    }

    [Fact]
    public void MxRecord_GetHashCode_SameValues_ShouldBeEqual()
    {
        // Arrange
        var record1 = new MxRecord("mail.example.com", 10);
        var record2 = new MxRecord("mail.example.com", 10);

        // Act & Assert
        record1.GetHashCode().Should().Be(record2.GetHashCode());
    }

    [Fact]
    public void MxRecord_GetHashCode_DifferentValues_ShouldBeDifferent()
    {
        // Arrange
        var record1 = new MxRecord("mail1.example.com", 10);
        var record2 = new MxRecord("mail2.example.com", 10);
        var record3 = new MxRecord("mail1.example.com", 20);

        // Act & Assert
        record1.GetHashCode().Should().NotBe(record2.GetHashCode());
        record1.GetHashCode().Should().NotBe(record3.GetHashCode());
    }

    [Fact]
    public void MxRecord_ToString_ShouldReturnFormattedString()
    {
        // Arrange
        var record = new MxRecord("mx.google.com", 5);

        // Act
        var toString = record.ToString();

        // Assert
        toString.Should().Contain("MxRecord");
        toString.Should().Contain("mx.google.com");
        toString.Should().Contain("5");
    }

    [Fact]
    public void MxRecord_WithEmptyExchange_ShouldWork()
    {
        // Arrange
        var record1 = new MxRecord("", 10);
        var record2 = new MxRecord("", 10);

        // Act & Assert
        record1.Exchange.Should().BeEmpty();
        record1.Equals(record2).Should().BeTrue();
        record1.GetHashCode().Should().Be(record2.GetHashCode());
    }

    [Fact]
    public void MxRecord_WithNegativePriority_ShouldWork()
    {
        // Arrange & Act
        var record = new MxRecord("mail.example.com", -1);

        // Assert
        record.Exchange.Should().Be("mail.example.com");
        record.Priority.Should().Be(-1);
    }

    [Fact]
    public void MxRecord_WithHighPriority_ShouldWork()
    {
        // Arrange & Act
        var record = new MxRecord("backup.example.com", 65535);

        // Assert
        record.Exchange.Should().Be("backup.example.com");
        record.Priority.Should().Be(65535);
    }

    [Fact]
    public void MxRecord_EqualityOperators_ShouldWorkWithNull()
    {
        // Arrange
        MxRecord? record1 = null;
        MxRecord? record2 = null;
        var record3 = new MxRecord("mail.example.com", 10);

        // Act & Assert
        (record1 == record2).Should().BeTrue();
        (record1 != record2).Should().BeFalse();
        (record1 == record3).Should().BeFalse();
        (record1 != record3).Should().BeTrue();
        (record3 == record1).Should().BeFalse();
        (record3 != record1).Should().BeTrue();
    }

    [Theory]
    [InlineData("mail.example.com", 10)]
    [InlineData("mx.google.com", 0)]
    [InlineData("", 999)]
    [InlineData("very-long-mail-server-hostname.example.com", 1)]
    public void MxRecord_WithVariousValues_ShouldPreserveData(string exchange, int priority)
    {
        // Arrange & Act
        var record = new MxRecord(exchange, priority);

        // Assert
        record.Exchange.Should().Be(exchange);
        record.Priority.Should().Be(priority);
    }
}