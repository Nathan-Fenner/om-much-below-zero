using Quintessential;
using Quintessential.Components;

public class FrozenComponent : ISimStateComponent
{
    public Identifier Id => "much_below_zero:frozen";

    public CycleEvent.CycleEventExecutionType CallbackType => CycleEvent.CycleEventExecutionType.None;

    public void OnBind(PartSimState self, Part arg1, Sim arg2)
    {

    }

    public void OnCycleCallback(Sim sim, CycleEvent.CycleEventExecutionType executionType)
    {

    }

    public void OnReset()
    {

    }

    public void OnUnbind(PartSimState self, Part arg1, Sim arg2)
    {

    }
}