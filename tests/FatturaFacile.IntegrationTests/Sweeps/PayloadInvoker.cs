// <copyright file="PayloadInvoker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using System.Text.Json;
using FatturaFacile.Api.Errors;
using FatturaFacile.Api.Operations;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.IntegrationTests.Sweeps;

/// <summary>Calls the request readers of the API and notes what would reach the client as a server error.</summary>
public static class PayloadInvoker
{
    private const string Id = "3f2a9c1e-5b7d-4e8a-9c3b-2d1f0a6e4b57";

    private static readonly Guid SampleId = new(0x3f2a9c1e, 0x5b7d, 0x4e8a, 0x9c, 0x3b, 0x2d, 0x1f, 0x0a, 0x6e, 0x4b, 0x57);

    private static readonly Type[] InputTypes = [typeof(JsonElement), typeof(JsonElement?), typeof(IQueryCollection), typeof(IFormCollection)];

    private static readonly Type[] CreatedTypes = [typeof(JsonFieldReader), typeof(IFormFile)];

    public static IReadOnlyList<MethodInfo> Readers(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        return
        [
            .. assembly.GetExportedTypes()
                .Where(type => !typeof(ControllerBase).IsAssignableFrom(type) && !type.ContainsGenericParameters)
                .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                .Where(method => IsCallable(method) && method.GetParameters().Any(ReadsInput)),
        ];
    }

    public static Task RunAsync(MethodInfo reader, ISet<string> failures)
    {
        ArgumentNullException.ThrowIfNull(reader);
        ArgumentNullException.ThrowIfNull(failures);
        return RunCoreAsync(reader, failures);
    }

    private static bool ReadsInput(ParameterInfo parameter) => InputTypes.Contains(parameter.ParameterType);

    private static bool IsCallable(MethodInfo method) =>
        !method.IsSpecialName && !method.ContainsGenericParameters && method.GetParameters().All(CanSupply);

    private static bool CanSupply(ParameterInfo parameter)
    {
        var type = parameter.ParameterType;
        return ReadsInput(parameter) || IsSimple(type) || IsValidator(type) || CreatedTypes.Contains(type);
    }

    private static bool IsSimple(Type type) =>
        type == typeof(Guid) || type == typeof(Guid?) || type == typeof(string) || IsFlagOrNumber(type);

    private static bool IsFlagOrNumber(Type type) => type == typeof(bool) || type == typeof(int) || type == typeof(CancellationToken);

    private static bool IsValidator(Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(IValidator<>);

    private static async Task RunCoreAsync(MethodInfo reader, ISet<string> failures)
    {
        var built = reader.ReturnType is { IsGenericType: true } generic && generic.GetGenericTypeDefinition() == typeof(Task<>)
            ? generic.GetGenericArguments()[0]
            : reader.ReturnType;
        var names = PayloadNames.Of(reader.DeclaringType!, built);
        var samples = new Samples(PayloadSamples.Bodies(names), PayloadSamples.Queries(names), PayloadSamples.Forms(names));

        for (var index = 0; index < samples.Count; index++)
        {
            var result = await InvokeAsync(reader, null, samples, index, failures);
            if (result is not null && result.GetType().Assembly == reader.DeclaringType!.Assembly)
            {
                await InvokeMembersAsync(result, samples, index, failures);
            }
        }
    }

    /// <summary>Calls the instance methods of a parsed payload, which is where such a reader builds its commands.</summary>
    /// <param name="payload">The parsed payload.</param>
    /// <param name="samples">The inputs.</param>
    /// <param name="index">The input to use.</param>
    /// <param name="failures">Collects what would be a server error.</param>
    /// <returns>A task.</returns>
    private static async Task InvokeMembersAsync(object payload, Samples samples, int index, ISet<string> failures)
    {
        var members = payload.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => IsCallable(method) && !string.Equals(method.Name, "<Clone>$", StringComparison.Ordinal));
        foreach (var member in members)
        {
            _ = await InvokeAsync(member, payload, samples, index, failures);
        }
    }

    private static async Task<object?> InvokeAsync(MethodInfo method, object? target, Samples samples, int index, ISet<string> failures)
    {
        var arguments = method.GetParameters().Select(parameter => Argument(parameter.ParameterType, samples, index)).ToArray();
        try
        {
            var result = method.Invoke(target, BindingFlags.DoNotWrapExceptions, binder: null, arguments, culture: null);
            if (result is not Task task)
            {
                return result;
            }

            await task;
            return task.GetType().GetProperty("Result")?.GetValue(task);
        }
#pragma warning disable CA1031 // Every exception is judged by the status the API would answer with.
        catch (Exception exception)
#pragma warning restore CA1031
        {
            if (ProblemMapper.FromException(exception).Status >= StatusCodes.Status500InternalServerError)
            {
                _ = failures.Add($"{method.DeclaringType!.Name}.{method.Name} {exception.GetType().Name}: {exception.Message}");
            }

            return null;
        }
    }

    private static object? Argument(Type type, Samples samples, int index) => type switch
    {
        _ when type == typeof(JsonElement) || type == typeof(JsonElement?) => samples.Bodies[index % samples.Bodies.Count],
        _ when type == typeof(IQueryCollection) => samples.Queries[index % samples.Queries.Count],
        _ when type == typeof(IFormCollection) => samples.Forms[index % samples.Forms.Count],
        _ when IsValidator(type) => Activator.CreateInstance(typeof(InlineValidator<>).MakeGenericType(type.GetGenericArguments())),
        _ => Simple(type, index),
    };

    private static object? Simple(Type type, int index)
    {
        var even = index % 2 == 0;
        return type switch
        {
            _ when type == typeof(Guid) => SampleId,
            _ when type == typeof(Guid?) => even ? SampleId : null,
            _ when type == typeof(string) => even ? "x" : Id,
            _ when type == typeof(bool) => even,
            _ when type == typeof(int) => index % 3,
            _ when type == typeof(CancellationToken) => CancellationToken.None,
            _ when type == typeof(JsonFieldReader) => new JsonFieldReader(),
            _ => null,
        };
    }

    private sealed record Samples(IReadOnlyList<JsonElement> Bodies, IReadOnlyList<IQueryCollection> Queries, IReadOnlyList<IFormCollection> Forms)
    {
        public int Count => Math.Max(Bodies.Count, Queries.Count);
    }
}
