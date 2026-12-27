using Quintessential;
using Quintessential.Components;

public class FuelComponent : IPartComponent
{
    // The Identifier of the component
    public Identifier Id => "much_below_zero:fuel";

    public void OnBind(Part self)
    {
        // Called when the component is added to a holder.
    }

    public void OnClone(ref Part cloned, Solution solution)
    {

    }

    public void OnReset()
    {

    }

    public void OnUnbind(Part self)
    {
        // Called when the component is removed from a holder.
    }
}