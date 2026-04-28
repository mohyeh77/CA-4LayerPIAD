using System.Linq.Expressions;

public interface ISpecification<T>
{
    // التعبير البرمجي الخاص بالتصفية (Where Clause)
    Expression<Func<T, bool>> Criteria { get; }

    // قائمة الكيانات المرتبطة التي نريد تضمينها (Include Clause)
    List<Expression<Func<T, object>>> Includes { get; }
}
