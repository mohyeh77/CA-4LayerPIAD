المسار: Infrastructure / Repositories / GenericRepository.cs
public class GenericRepository<T> : IRepository<T> where T : class, IAggregateRoot
{
    protected readonly ApplicationDbContext _context;

    public GenericRepository(ApplicationDbContext context)
    {
        _context = context; [2]
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Set<T>().FindAsync(new object[] { id }, ct);
    }

    public async Task<IReadOnlyList<T>> ListAllAsync(CancellationToken ct = default)
    {
        return await _context.Set<T>().ToListAsync(ct); [3]
    }

    // تطبيق منطق الـ Specification Pattern لجعل المستودع العام ذكياً [479، 480]
    public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec, CancellationToken ct = default)
    {
        var query = _context.Set<T>().AsQueryable();

        // تطبيق الفلتر (Criteria)
        if (spec.Criteria != null) query = query.Where(spec.Criteria);

        // تطبيق التضمينات (Includes) لمنع مشكلة الـ Null في الكيانات المرتبطة
        query = spec.Includes.Aggregate(query, (current, include) => current.Include(include));

        return await query.ToListAsync(ct);
    }

    public async Task AddAsync(T entity, CancellationToken ct = default)
    {
        await _context.Set<T>().AddAsync(entity, ct);
    }

    public void Update(T entity) => _context.Set<T>().Update(entity);
    public void Delete(T entity) => _context.Set<T>().Remove(entity);
}

