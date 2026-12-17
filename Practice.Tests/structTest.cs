using Practice.Core;

namespace Practice.Tests;

public class StructTests
{

    [Fact]
    public void StructCopy_Changed_CallerUnchanged()
    {
        var s1 = new PointS { X = 1 };
        var s2 = s1;
        s2.X = 2;

        Assert.Equal(1, s1.X);
    }

    [Fact]
    public void Struct_PassedToMethod_CallerUnchanged()
    {
        var s = new PointS { X = 1 };
        Class1.BumpForStruct(s);
        Assert.Equal(1, s.X);
    }

    [Fact]
    public void Class_PassedToMethod_CallerChanged()
    {
        var c = new PointC { X = 1 };
        Class1.BumpForClass(c);
        Assert.Equal(2, c.X);
    }

    [Fact]
    public void Struct_WithRef_CallerChanged()
    {
        var s = new PointS { X = 1 };
        Class1.BumpRef(ref s);
        Assert.Equal(2, s.X);
    }

    [Fact]
    public void Class_WithSameValue_NotEqual()
    {
        var c1 = new PointC { X = 1 };
        var c2 = new PointC { X = 1 };
        Assert.False( c1 == c2);
    }

    [Fact]
    public void Record_SameValues_Equal()
    {
        var r1 = new TestResult("5V Rail", 4.98, true);
        var r2 = new TestResult("5V Rail", 4.98, true);
        Assert.True(r1 == r2);
    }

}