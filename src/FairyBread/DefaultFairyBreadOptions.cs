namespace FairyBread;

public class DefaultFairyBreadOptions : IFairyBreadOptions
{
    /// <inheritdoc/>
    public virtual bool ThrowIfNoValidatorsFound { get; set; } = true;

    /// <inheritdoc/>
    public Func<ObjectTypeConfiguration, ObjectFieldConfiguration, ArgumentConfiguration, bool> ShouldValidateArgument { get; set; }
        = (o, f, a) => true;
}
