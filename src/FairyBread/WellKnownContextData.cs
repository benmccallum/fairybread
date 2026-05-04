namespace FairyBread;

internal sealed class FairyBreadFieldFeature
{
    public bool DontValidate { get; set; }

    public bool DontValidateImplicitly { get; set; }

    public List<Type>? ExplicitValidatorTypes { get; set; }

    public IReadOnlyList<ValidatorDescriptor>? ValidatorDescriptors { get; set; }
}
