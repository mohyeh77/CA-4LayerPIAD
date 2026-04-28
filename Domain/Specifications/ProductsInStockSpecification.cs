using Domain.Aggregates.ProductAggregate;


// اشتغل بعد لما عملنا الواجهة بتاعة specification
// وكمان عملنا كلاس الـ BaseSpecification
// معرفة ما الغاية من ذلك؟
// الغاية من ذلك هو اننا نقدر نعمل فلترة للبيانات بطريقة منظمة ومرنة، بحيث نقدر نحدد شروط البحث والتضمينات (Includes) اللي عايزينها بدون ما نكرر الكود في كل مرة. ده بيساعدنا على تحسين الأداء وتنظيم الكود بشكل أفضل.
// هل هذا هو المكان المناسب داخل هذه الطبقة؟
// نعم، هذا هو المكان المناسب داخل طبقة الـ Domain، لأن الـ Specification هو جزء من منطق المجال (Domain Logic) ويعبر عن شروط البحث والتصفية للكيانات (Entities) في النظام. وضعه هنا يساعد على الحفاظ على تنظيم الكود وفصل المسؤوليات بين الطبقات المختلفة.
public class ProductsInStockSpecification : BaseSpecification<Product>
{
    public ProductsInStockSpecification()
        : base(p => p.StockQuantity > 0) // قاعدة البحث: الكمية أكبر من صفر
    {
        AddInclude(p => p.CategoryId); // تضمين بيانات التصنيف
    }
}
