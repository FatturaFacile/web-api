// <copyright file="EnasarcoErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class EnasarcoErrorsTests
{
    [Fact]
    public void MissingParameters_RefusesTheAgentTypeFieldWithTheYear()
    {
        var error = EnasarcoErrors.MissingParameters(2026, "single_mandate");

        var message = Assert.Single(error.Errors["agent_type"]);
        Assert.Equal("There are no ENASARCO parameters for 2026 and the agent type [single_mandate].", message);
    }
}
