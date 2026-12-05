namespace HM_webapi_7.Cqrs.Abstractions
{
    public interface ICommandHandler<in TCommand, out TResult>
    {
        TResult Handle(TCommand command);
    }
}
