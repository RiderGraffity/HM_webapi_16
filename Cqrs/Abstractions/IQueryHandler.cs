namespace HM_webapi_7.Cqrs.Abstractions
{
    public interface IQueryHandler<in TQuery, out TResult>
    {
        TResult Handle(TQuery query);
    }
}
