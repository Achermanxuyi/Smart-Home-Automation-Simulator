public abstract class ConnectionComputer : ConnectionNode, IConnectionAcceptor
{
    public abstract void Accept(Value value, int depth, InputConnector from);
    public virtual void ShowStuff() { }
    public virtual void HideStuff() { }
}
