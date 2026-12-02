using Allumeria.Blocks.Fluids;

internal class FluidEntry : Dictionary<string, object?>
{
    public string? Id => TryGetValue("id", out var val) ? (string?)val : null;

    public FluidEntry(Fluid fluid)
    {
        this["id"] = fluid.strID;

        var className = fluid.GetType().Name;
        if (className != "Fluid")
            this["class"] = className[5..];

        if (fluid is FluidFlowing flowingFluid)
        {
            if (Reflection.GetPrivate<int>(flowingFluid, "flowSteps", out var flowSteps))
                this["flowSteps"] = flowSteps;

            if (Reflection.GetPrivate<int>(flowingFluid, "flowDelay", out var flowDelay))
                this["flowDelay"] = flowDelay;
        }

        this["lightFalloff"] = fluid.lightFalloff.Select(value => (int)value).ToArray();

        if (fluid.transparent)
            this["transparent"] = true;

        if (fluid.emitsLight)
            this["lightEmission"] = fluid.lightEmission.Select(b => (int)b).ToArray()[0..3];

        if (
            fluid.mapColourEstimate[0] != 255
            || fluid.mapColourEstimate[1] != 0
            || fluid.mapColourEstimate[2] != 255
        )
            this["mapColour"] = fluid.mapColourEstimate.Select(b => (int)b);
    }
}

internal static class FluidParser
{
    public static Dictionary<Fluid, FluidEntry> entries = [];

    public static Dictionary<Fluid, FluidEntry> Parse()
    {
        foreach (var fluid in Fluid.fluids)
            entries[fluid] = new FluidEntry(fluid);

        return entries;
    }
}
