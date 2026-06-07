namespace Kolosium.Exception;

public class ClientIsMadeAlready(string msg) : System.Exception(msg);
public class DoesNotExistsException(string msg) : System.Exception(msg);
public class MaxFivePurchasesException(string msg) :  System.Exception(msg);
