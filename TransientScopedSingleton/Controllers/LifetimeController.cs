using Microsoft.AspNetCore.Mvc;
using TransientScopedSingleton.Services;

public class LifetimeController : Controller
{
    private readonly TransientService _t1;
    private readonly TransientService _t2;

    private readonly ScopedService _s1;
    private readonly ScopedService _s2;

    private readonly SingletonService _sg1;
    private readonly SingletonService _sg2;

    public LifetimeController(
        TransientService t1,
        TransientService t2,
        ScopedService s1,
        ScopedService s2,
        SingletonService sg1,
        SingletonService sg2)               //controller+Service..
    {
        _t1 = t1;
        _t2 = t2;

        _s1 = s1;
        _s2 = s2;

        _sg1 = sg1;
        _sg2 = sg2;
    }

    public IActionResult Index()
    {
        ViewBag.Transient1 = _t1.Id;        //Read Id from Transient → freshly generated
        ViewBag.Transient2 = _t2.Id;

        ViewBag.Scoped1 = _s1.Id;              //Read Id from Scoped → same for entire request
        ViewBag.Scoped2 = _s2.Id;

        ViewBag.Singleton1 = _sg1.Id;
        ViewBag.Singleton2 = _sg2.Id;

        return View();          // Stores values in ViewBag and return the razor view.
    }
}
