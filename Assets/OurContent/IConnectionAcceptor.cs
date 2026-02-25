public interface IConnectionAcceptor
{
    public void Accept(ConnectionNode.Value value, int depth, InputConnector from);
}