using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Common
{
    public interface IAggregateRoot
    {
        // قائمة أحداث الدومين نالتي وقعت داخل هذا الـ Aggregate
        IReadOnlyCollection<IDomainEvent> DomainEvents { get; }
        // دالة لتفريغ الأحداث بعد معالجتها
        void ClearDomainEvents();
        // خاصية للتحكم في الـ Concurrency )منع تضارب التعيدل(
        // في نفس الوقت نستخدمها للتأكد أن شخصين لم يعدلا نفس الـ Aggregate
        int Version { get; }
        
        // أنا عايز أعمل حاجة في الواجهة بحيث أي كلاس يورثه أقدر اخد داتا موحدة أياً كان نوع الكلاس 
        //public string objIdentity(Type T);
    }
}

