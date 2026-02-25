
public class ConnectionComputerAdaptor : ConnectionComputer
{
    public ConnectionComputer[] computers;

    public override void Accept(Value value, int depth, InputConnector from)
    {
        foreach (ConnectionComputer computer in computers)
        {
            computer.Accept(value, depth, from);
        }
    }
}