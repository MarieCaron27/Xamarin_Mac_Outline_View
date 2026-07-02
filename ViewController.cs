using ObjCRuntime;

namespace vues_hierarchiques;

public partial class ViewController : NSViewController
{
    protected ViewController(NativeHandle handle) : base(handle)
    {
        // This constructor is required if the view controller is loaded from a xib or a storyboard.
        // Do not put any initialization here, use ViewDidLoad instead.
    }

    public override void ViewDidLoad()
    {
        base.ViewDidLoad();
    }

    public override NSObject RepresentedObject
    {
        get => base.RepresentedObject;
        set
        {
            base.RepresentedObject = value;

            // Update the view, if already loaded.
        }
    }
    
    public override void AwakeFromNib()
    {
        base.AwakeFromNib ();

        // Create data source and populate
        var DataSource = new ProductOutlineDataSource ();

        var Vegetables = new Product ("Vegetables", "Greens and Other Produce");
        Vegetables.Products.Add (new Product ("Cabbage", "Brassica oleracea - Leaves, axillary buds, stems, flowerheads"));
        Vegetables.Products.Add (new Product ("Turnip", "Brassica rapa - Tubers, leaves"));
        Vegetables.Products.Add (new Product ("Radish", "Raphanus sativus - Roots, leaves, seed pods, seed oil, sprouting"));
        Vegetables.Products.Add (new Product ("Carrot", "Daucus carota - Root tubers"));
        DataSource.Products.Add (Vegetables);
        
        var Fruits = new Product ("Fruits", "Fruit is a part of a flowering plant that derives from specific tissues of the flower");
        Fruits.Products.Add (new Product ("Grape", "True Berry"));
        Fruits.Products.Add (new Product ("Cucumber", "Pepo"));
        Fruits.Products.Add (new Product ("Orange", "Hesperidium"));
        Fruits.Products.Add (new Product ("Blackberry", "Aggregate fruit"));
        DataSource.Products.Add (Fruits);

        var Meats = new Product ("Meats", "Lean Cuts");
        Meats.Products.Add (new Product ("Beef", "Cow"));
        Meats.Products.Add (new Product ("Pork", "Pig"));
        Meats.Products.Add (new Product ("Veal", "Young Cow"));
        DataSource.Products.Add (Meats);

        // Populate the outline
        ProductOutline.DataSource = DataSource;
        ProductOutline.Delegate = new ProductOutlineDelegate (DataSource);

    }
}