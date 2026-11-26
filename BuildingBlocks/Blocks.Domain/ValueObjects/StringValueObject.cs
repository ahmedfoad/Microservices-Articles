namespace Blocks.Domain.ValueObjects;


public abstract class StringValueObject : IEquatable<StringValueObject>
{
    public string Value { get; protected set; } = default!;

    public override string ToString() => Value.ToString();
    public override int GetHashCode() => Value.GetHashCode();

    public bool Equals(StringValueObject? other)
     => Value.Equals(other?.Value);

    // cust as string operator
    public static implicit operator string(StringValueObject @object)
        => @object.Value;
}
