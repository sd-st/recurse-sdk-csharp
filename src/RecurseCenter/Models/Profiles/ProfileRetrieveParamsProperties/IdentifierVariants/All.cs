using RecurseCenter.Core;

namespace RecurseCenter.Models.Profiles.ProfileRetrieveParamsProperties.IdentifierVariants;

public sealed record class Long(long Value) : Identifier, IVariant<Long, long>
{
    public static Long From(long value)
    {
        return new(value);
    }

    public override void Validate() { }
}

public sealed record class String(string Value) : Identifier, IVariant<String, string>
{
    public static String From(string value)
    {
        return new(value);
    }

    public override void Validate() { }
}
