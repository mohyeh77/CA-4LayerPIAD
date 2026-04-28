using System.Linq.Expressions;

public abstract class BaseSpecification<T> : ISpecification<T>
{
    // تعريف التعبير البرمجي (Expression) للتصفية
    public Expression<Func<T, bool>> Criteria { get; }

    // تعريف قائمة للتضمينات (Includes) لجلب البيانات المرتبطة
    public List<Expression<Func<T, object>>> Includes { get; } = new List<Expression<Func<T, object>>>();

    // Constructor يستقبل قاعدة التصفية الأساسية
    protected BaseSpecification(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }

    // Method لإضافة الكيانات المرتبطة (مثل Category عند جلب Product)
    protected void AddInclude(Expression<Func<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }
}
