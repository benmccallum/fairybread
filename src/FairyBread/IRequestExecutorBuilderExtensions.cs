namespace Microsoft.Extensions.DependencyInjection;

public static class IRequestExecutorBuilderExtensions
{
    public static IRequestExecutorBuilder AddFairyBread(
        this IRequestExecutorBuilder requestExecutorBuilder,
        Action<IFairyBreadOptions>? configureOptions = null)
    {
        var services = requestExecutorBuilder.Services;

        var options = new DefaultFairyBreadOptions();
        configureOptions?.Invoke(options);
        services.TryAddSingleton<IFairyBreadOptions>(options);

        services.TryAddSingleton<IValidatorRegistry>(sp =>
            new DefaultValidatorRegistry(services, sp.GetRequiredService<IFairyBreadOptions>()));
        services.TryAddSingleton<IValidatorProvider, DefaultValidatorProvider>();

        services.TryAddSingleton<IValidationErrorsHandler, DefaultValidationErrorsHandler>();

        // HC v16 schema services no longer chain to app services, so bridge each
        // FairyBread service so that the singleton lives on the app side (where
        // user customizations are registered) and is reachable from schema-build
        // and request-time code paths via schema services.
        requestExecutorBuilder.ConfigureSchemaServices(schemaServices =>
        {
            schemaServices.AddSingleton<IFairyBreadOptions>(sp =>
                sp.GetRequiredService<IRootServiceProviderAccessor>()
                    .ServiceProvider.GetRequiredService<IFairyBreadOptions>());
            schemaServices.AddSingleton<IValidatorRegistry>(sp =>
                sp.GetRequiredService<IRootServiceProviderAccessor>()
                    .ServiceProvider.GetRequiredService<IValidatorRegistry>());
            schemaServices.AddSingleton<IValidatorProvider>(sp =>
                sp.GetRequiredService<IRootServiceProviderAccessor>()
                    .ServiceProvider.GetRequiredService<IValidatorProvider>());
            schemaServices.AddSingleton<IValidationErrorsHandler>(sp =>
                sp.GetRequiredService<IRootServiceProviderAccessor>()
                    .ServiceProvider.GetRequiredService<IValidationErrorsHandler>());
        });

        requestExecutorBuilder.TryAddTypeInterceptor<ValidationMiddlewareInjector>();

        return requestExecutorBuilder;
    }
}
