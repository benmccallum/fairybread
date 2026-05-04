[SuppressMessage("Design", "CA1050:Declare types in namespaces")]
public static class ModuleInitializer
{
    [ModuleInitializer]
    public static void Init()
    {
        VerifierSettings.IgnoreStackTrace();

        // HC v16's OperationResult exposes a deep object graph (Document, Operation,
        // Schema, Features, ...) that's irrelevant to our snapshot tests. Render it
        // as canonical GraphQL response JSON instead.
        VerifierSettings.TreatAsString<OperationResult>(
            (result, _) => result.ToJson(withIndentations: true),
            checkInheritance: true);
    }
}
