namespace Estoque.Domain;
public class BusinessException(string mensagem) : Exception(mensagem) { }
public class NotFoundException(string mensagem) : Exception(mensagem) { }
