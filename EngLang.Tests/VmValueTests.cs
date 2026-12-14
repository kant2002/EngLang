using EngLang.Vm;
using System;
using Xunit;

namespace EngLang.Tests;

public class VmValueTests
{
    [Fact]
    public void MathOperationsOverNatural()
    {
        var op1 = new VmValue(10);
        var op2 = new VmValue(2);

        var sum = op1 + op2;
        Assert.Equal(VmValue.VmValueType.Long, sum.Type);
        Assert.Equal(12L, sum.Value);

        var diff = op1 - op2;
        Assert.Equal(VmValue.VmValueType.Long, diff.Type);
        Assert.Equal(8L, diff.Value);

        var mul = op1 * op2;
        Assert.Equal(VmValue.VmValueType.Long, mul.Type);
        Assert.Equal(20L, mul.Value);

        var div = op1 / op2;
        Assert.Equal(VmValue.VmValueType.Long, div.Type);
        Assert.Equal(5L, div.Value);
    }

    [Fact]
    public void MathOperationsOverRational()
    {
        var op1 = new VmValue(1, 2);
        var op2 = new VmValue(1, 3);

        var sum = op1 + op2;
        Assert.Equal(VmValue.VmValueType.Rational, sum.Type);
        Assert.Equal(new VmValue(5, 6), sum);

        var diff = op1 - op2;
        Assert.Equal(VmValue.VmValueType.Rational, diff.Type);
        Assert.Equal(new VmValue(1, 6), diff);

        var mul = op1 * op2;
        Assert.Equal(VmValue.VmValueType.Rational, mul.Type);
        Assert.Equal(new VmValue(1, 6), mul);

        var div = op1 / op2;
        Assert.Equal(VmValue.VmValueType.Rational, div.Type);
        Assert.Equal(new VmValue(3, 2), div);
    }

    [Fact]
    public void ComparisonOperatorsOverNatural()
    {
        var op1 = new VmValue(10);
        var op2 = new VmValue(2);
        Assert.True(op1 > op2);
        Assert.False(op1 < op2);
        Assert.True(op1 >= op2);
        Assert.False(op1 <= op2);
        Assert.False(op1 == op2);
        Assert.True(op1 != op2);
    }

    [Fact]
    public void ComparisonOperatorsOverRational()
    {
        var op1 = new VmValue(1, 2);
        var op2 = new VmValue(1, 3);
        Assert.True(op1 > op2);
        Assert.False(op1 < op2);
        Assert.True(op1 >= op2);
        Assert.False(op1 <= op2);
        Assert.False(op1 == op2);
        Assert.True(op1 != op2);
    }

    [Fact]
    public void ComparisonOperatorsOverDifferentMetricsDoesnotWork()
    {
        var op1 = new VmValue(10, "cm");
        var op2 = new VmValue(2, "m");
        Assert.Throws<InvalidOperationException>(() => op1 > op2);
        Assert.Throws<InvalidOperationException>(() => op1 < op2);
        Assert.Throws<InvalidOperationException>(() => op1 >= op2);
        Assert.Throws<InvalidOperationException>(() => op1 <= op2);
        Assert.False(op1 == op2);
        Assert.True(op1 != op2);
    }
    [Fact]
    public void MathOperationsOverDifferentMetricsDoesnotWork()
    {
        var op1 = new VmValue(10, "cm");
        var op2 = new VmValue(2, "m");

        Assert.Throws<InvalidOperationException>(() => op1 + op2);
        Assert.Throws<InvalidOperationException>(() => op1 - op2);
        Assert.Throws<InvalidOperationException>(() => op1 * op2);
        Assert.Throws<InvalidOperationException>(() => op1 / op2);
    }

}
