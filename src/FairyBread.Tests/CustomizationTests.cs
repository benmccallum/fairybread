namespace FairyBread.Tests;

public class CustomizationTests
{
    private const string Query = @"query { read(foo: { someInteger: 1, someString: ""hello"" }) }";

    private static async Task<IRequestExecutor> GetRequestExecutorAsync(
        Action<IServiceCollection> preBuildProviderAction)
    {
        var services = new ServiceCollection();
        services.AddValidatorsFromAssemblyContaining<CustomValidator>();
        preBuildProviderAction?.Invoke(services);

        return await services
            .AddGraphQL()
            .AddQueryType<QueryType>()
            .AddMutationType<MutationType>()
            .AddFairyBread()
            .BuildRequestExecutorAsync();
    }

    [Fact]
    public async Task CustomValidationResultHandler_Works()
    {
        // Arrange
        var executor = await GetRequestExecutorAsync(services =>
        {
            services.AddSingleton<IValidationErrorsHandler, CustomValidationErrorsHandler>();
        });

        // Act
        var result = await executor.ExecuteAsync(Query) as IExecutionResult;

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result!.ExpectOperationResult().Errors);
        Assert.NotEmpty(result.ExpectOperationResult().Errors);
        Assert.True(result.ExpectOperationResult().Errors!.All(e => e.Message == "lol"));
    }

    public class CustomValidationErrorsHandler : DefaultValidationErrorsHandler
    {
        protected override ErrorBuilder CreateErrorBuilder(IMiddlewareContext context, string argName, IValidator val, ValidationFailure failure) =>
            base.CreateErrorBuilder(context, argName, val, failure)
                .SetMessage("lol");
    }

    [Fact]
    public async Task CustomValidatorProvider_Works()
    {
        // Arrange
        var executor = await GetRequestExecutorAsync(services =>
        {
            services.AddSingleton<IValidatorProvider, CustomValidatorProvider>();
        });

        // Act
        var result = await executor.ExecuteAsync(Query);

        // Assert
        await Verifier.Verify(result);
    }

    public class CustomValidatorProvider : DefaultValidatorProvider
    {
        public CustomValidatorProvider(IServiceProvider serviceProvider, IFairyBreadOptions options)
            : base(null!) { }

        public override IEnumerable<ResolvedValidator> GetValidators(IMiddlewareContext context, IInputValueDefinition argument)
            => (argument as IRuntimeTypeProvider)?.RuntimeType == typeof(FooInputDto)
                ? ([new ResolvedValidator(new CustomValidator())])
                : base.GetValidators(context, argument);
    }

#pragma warning disable CA1822 // Mark members as static
    public class QueryType
    {
        public string Read(FooInputDto foo) => $"{foo};";
    }

    public class MutationType
    {
        public string Write(FooInputDto foo) => $"{foo};";
    }

    public class FooInputDto
    {
        public int SomeInteger { get; set; }

        public string SomeString { get; set; } = "";

        public override string ToString() =>
            $"SomeInteger: {SomeInteger}, " +
            $"SomeString: {SomeString}";
    }

    public class CustomValidator : AbstractValidator<FooInputDto>
    {
        public CustomValidator()
        {
            RuleFor(x => x.SomeInteger)
                .GreaterThanOrEqualTo(999);
        }
    }
}
