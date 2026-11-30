using Cairo;

using Gdk;

using Gtk;

using Pango;

using System;

using System.Reflection.Emit;
public class Background : Gtk.Window
{
    public Background() : base("Background")
    {
        SetDefaultSize(400, 300);

        Maximize();

        Gdk.Color White = new Gdk.Color();

        Gdk.Color.Parse("#FFFFFF", ref White);

        ModifyBg(StateType.Normal, White);

        ShowAll();

    }
}
public class SelectionBox : Gtk.Window
{
    private Simulationbox simulationBox;

    Gtk.Scale speedslider = new Gtk.Scale(Orientation.Horizontal, 1, 1000, 1);

    Gtk.Scale atomslider = new Gtk.Scale(Orientation.Horizontal, 0, 10000, 1);

    private VBox IsoBox;

    private string chosenIsotope = "Uranium235";

    public SelectionBox(Simulationbox passedSimulationBox) : base("Selection Box")

    {
        simulationBox = passedSimulationBox;

        SetDefaultSize(400, 300);

        Gdk.Color Gray = new Gdk.Color();

        Gdk.Color.Parse("#808080", ref Gray);
        Gtk.Label SpeedsliderLabel = new Gtk.Label("Speed (time):");

        SpeedsliderLabel.SetSizeRequest(100, -1);

        SpeedsliderLabel.Xalign = 0;

        Gtk.Label AtomsliderLabel = new Gtk.Label("# of Atoms (atomnum):");

        AtomsliderLabel.SetSizeRequest(100, -1);

        AtomsliderLabel.Xalign = 0;

        VBox box = new VBox(false, 15);

        box.BorderWidth = 20;

        speedslider.Value = 50;

        atomslider.Value = 50;

        Frame ControlFrame = new Frame("Simulation Settings");

        VBox ControlBox = new VBox(false, 10);

        Gtk.Expander TimedropDown = new Gtk.Expander("What does time do?");

        Gtk.Label TimeDropDownText = new Gtk.Label("in years, how quickly the simulation progresses. ");

        TimeDropDownText.LineWrap = true;

        TimedropDown.Add(TimeDropDownText);

        Gtk.Expander AtomsDropDOwn = new Gtk.Expander("What does atomnum mean?");

        Gtk.Label AtomDropDOwnText = new Gtk.Label("Controls the number of radioactive atoms ");

        AtomDropDOwnText.LineWrap = true;

        AtomsDropDOwn.Add(AtomDropDOwnText);

        ControlBox.PackStart(SpeedsliderLabel, false, false, 0);

        ControlBox.PackStart(speedslider, false, false, 0);

        ControlBox.PackStart(TimedropDown, false, false, 0);

        ControlBox.PackStart(AtomsliderLabel, false, false, 0);

        ControlBox.PackStart(atomslider, false, false, 0);

        ControlBox.PackStart(AtomsDropDOwn, false, false, 0);

        ControlFrame.Add(ControlBox);

        Frame IsotopeFrame = new Frame("Radioactive Isotope");

        VBox IsotopeSelectionBox = new VBox(false, 10);

        HBox DecayTypeBox = new HBox(false, 5);

        Button AlphaButton = new Button("Alpha");

        Button BetaButton = new Button("Beta");

        Button GammaButton = new Button("Gamma");

        DecayTypeBox.PackStart(AlphaButton, true, true, 0);

        DecayTypeBox.PackStart(BetaButton, true, true, 0);

        DecayTypeBox.PackStart(GammaButton, true, true, 0);

        IsotopeSelectionBox.PackStart(DecayTypeBox, false, false, 0);

        IsoBox = new VBox(false, 10);

        IsotopeSelectionBox.PackStart(IsoBox, false, false, 0);

        AlphaButton.Clicked += AlphaButtonClicked;

        BetaButton.Clicked += BetaButtonClicked;

        GammaButton.Clicked += GammaButtonClicked;

        ShowIsotopes("Alpha");

        IsotopeFrame.Add(IsotopeSelectionBox);

        Button SimualtionStart = new Button("SIMULATION START");

        SimualtionStart.Clicked += OnButtonClicked;

        SimualtionStart.SetSizeRequest(-1, 45);

        box.PackStart(ControlFrame, false, false, 0);

        box.PackStart(IsotopeFrame, false, false, 0);

        box.PackStart(SimualtionStart, false, false, 0);

        Add(box);

        Gdk.Screen screen = Gdk.Screen.Default;

        int scWidth = screen.Width;

        int scHeight = screen.Height;

        int panelWidth = 450;

        SetDefaultSize(panelWidth, scHeight);

        SetSizeRequest(panelWidth, scHeight);

        Move(scWidth - panelWidth, 0);

        ShowAll();
    }
    private void AlphaButtonClicked(object sender, EventArgs e)

    {
        ShowIsotopes("Alpha");
    }
    private void BetaButtonClicked(object sender, EventArgs e)

    {
        ShowIsotopes("Beta");
    }
    private void GammaButtonClicked(object sender, EventArgs e)
    {

        ShowIsotopes("Gamma");
    }
    private void ShowIsotopes(string decayType)

    {
        foreach (Widget child in IsoBox.Children)

        {
            IsoBox.Remove(child);

            child.Destroy();
        }
        string[] isotopes;

        switch (decayType)
        {
            case "Alpha":

                isotopes = new string[]
                {
                    "Uranium235","Radon222","Polonium210"
                };

                break;

            case "Beta":

                isotopes = new string[]
                {
                    "Carbon14","Tritium","Strontium90"
                };

                break;

            case "Gamma":

                isotopes = new string[]
                {
                    "Technetium99m","Barium137m","Indium115m"
                };

                break;

            default:

                return;
        }

        RadioButton FirstButton = null;

        foreach (string isotope in isotopes)
        {
            RadioButton IsotopeButton;

            if (FirstButton == null)
            {
                IsotopeButton = new RadioButton(isotope);

                FirstButton = IsotopeButton;
            }
            else
            {
                IsotopeButton = new RadioButton(FirstButton, isotope);
            }

            IsotopeButton.Toggled += delegate

            {
                if (IsotopeButton.Active)
                {

                    chosenIsotope = isotope;
                }
            };

            IsoBox.PackStart(IsotopeButton, false, false, 0);
        }

        FirstButton.Active = true;

        IsoBox.ShowAll();
    }
    public string Radiobuttonseleted()
    {
        Console.WriteLine(chosenIsotope);

        return chosenIsotope;
    }
    public double GetAtomNumber()
    {

        double atoms;

        atoms = atomslider.Value;

        Console.WriteLine(atoms);

        return atoms;
    }
    public int GetDeltaTime()
    {
        int deltaTime;

        deltaTime = (int)speedslider.Value;

        Console.WriteLine(deltaTime);

        return deltaTime;
    }
    private void OnButtonClicked(object sender, EventArgs e)
    {
        int numberOfAtoms = Convert.ToInt32(GetAtomNumber());

        string optionselcted = Radiobuttonseleted();

        StartSimulation(numberOfAtoms, GetAtomLists(optionselcted));

    }
    public void StartSimulation(int passedAtoms, LinkedList<double> passedAtomtype)
    {
        double decayConstant = passedAtomtype.ListIndexer(0);

        string decaytype = DepackDecayType((int)passedAtomtype.ListIndexer(1));

        int atomicNumber = (int)passedAtomtype.ListIndexer(2);

        simulationBox.ShowAll();

        simulationBox.Fullscreen();

        DecaySimulation.Decaysimulation(passedAtoms, decayConstant, GetDeltaTime() / 100.0, decaytype);
    }
    public LinkedList<double> GetAtomLists(string passedAtomname)
    {

        LinkedList<double> Uranium235 = new LinkedList<double>();

        Uranium235.Insert(Math.Log(2) / 700000000);

        Uranium235.Insert(1);

        Uranium235.Insert(92);

        LinkedList<double> Radon222 = new LinkedList<double>();

        Radon222.Insert(Math.Log(2) / (4 / 365.25));

        Radon222.Insert(1);

        Radon222.Insert(86);

        LinkedList<double> Polonium210 = new LinkedList<double>();

        Polonium210.Insert(Math.Log(2) / (138 / 365.25));

        Polonium210.Insert(1);

        Polonium210.Insert(84);

        LinkedList<double> Carbon14 = new LinkedList<double>();

        Carbon14.Insert(Math.Log(2) / 5730);

        Carbon14.Insert(2);

        Carbon14.Insert(6);

        LinkedList<double> Tritium = new LinkedList<double>();

        Tritium.Insert(Math.Log(2) / 12);

        Tritium.Insert(2);

        Tritium.Insert(1);

        LinkedList<double> Strontium90 = new LinkedList<double>();

        Strontium90.Insert(Math.Log(2) / 29);

        Strontium90.Insert(2);

        Strontium90.Insert(38);

        LinkedList<double> Technetium99m = new LinkedList<double>();

        Technetium99m.Insert(Math.Log(2) / (6 / 24 / 365.25));

        Technetium99m.Insert(3);

        Technetium99m.Insert(43);

        LinkedList<double> Barium137m = new LinkedList<double>();

        Barium137m.Insert(Math.Log(2) / (2.5 / 60 / 24 / 365.25));

        Barium137m.Insert(3);

        Barium137m.Insert(56);

        LinkedList<double> Indium115m = new LinkedList<double>();

        Indium115m.Insert(Math.Log(2) / (4 / 24 / 365.25));

        Indium115m.Insert(3);

        Indium115m.Insert(49);

        switch (passedAtomname)
        {

            case "Uranium235":

                return Uranium235;

            case "Radon222":

                return Radon222;

            case "Polonium210":

                return Polonium210;

            case "Carbon14":

                return Carbon14;

            case "Tritium":

                return Tritium;

            case "Strontium90":

                return Strontium90;

            case "Technetium99m":

                return Technetium99m;

            case "Barium137m":

                return Barium137m;

            case "Indium115m":

                return Indium115m;

        }

        return null;
    }
    public string DepackDecayType(int PassedDecayValue)
    {
        switch (PassedDecayValue)
        {
            case 1:

                {
                    return "Alpha";
                }
            case 2:

                {
                    return "Beta";
                }
            case 3:

                {
                    return "Gamma";
                }

            default: return null;
        }
    }
}
public class Simulationbox : Gtk.Window
{
    private Simulationbox simulationBox;

    public Simulationbox() : base("Simulation")

    {
        SetDefaultSize(400, 300);

        Gdk.Color Black = new Gdk.Color();

        Gdk.Color.Parse("#000000", ref Black);

        ModifyBg(StateType.Normal, Black);

        Gdk.Screen screen = Gdk.Screen.Default;

        int scWidth = screen.Width;

        int scHeight = screen.Height;

        int panelHeight = scHeight;

        SetDefaultSize((scWidth - 475), panelHeight);

        Move(0, 0);

        VBox MainBox = new VBox(false, 5);

        Gtk.DrawingArea drawingArea = new Gtk.DrawingArea();

        Gtk.DrawingArea graphboxa = new Gtk.DrawingArea();

        graphboxa.SetSizeRequest(-1, 250);

        MainBox.PackStart(drawingArea, true, true, 0);

        MainBox.PackStart(graphboxa, false, true, 0);

        Add(MainBox);

        DecaySimulation.DrawingArea(drawingArea);

        DecaySimulation.GraphDrawingArea(graphboxa);

        ShowAll();
    }
}
partial class Program
{
    static void Main(string[] args)
    {
        Application.Init();

        Background background = new Background();

        Simulationbox simulation = new Simulationbox();

        SelectionBox selectionBox = new SelectionBox(simulation);

        background.Show();

        selectionBox.Show();

        Application.Run();
    }
}
public class LinkedNode<T>
{
    public T data;
    public LinkedNode<T> next;
    public LinkedNode(T data)
    {
        this.data = data;

        this.next = null;
    }
    public LinkedNode(T data, LinkedNode<T> next)
    {
        this.data = data;

        this.next = next;
    }
}
public class LinkedList<T>
{
    public LinkedNode<T> head;
    public LinkedList()
    {
        this.head = null;
    }
    public void Insert(T data)
    {
        LinkedNode<T> newNode = new LinkedNode<T>(data);

        if (head != null)
        {
            LinkedNode<T> current = this.head;

            while (current.next != null)
            {
                current = current.next;
            }
            current.next = newNode;

        }
        else
        {
            this.head = newNode;
        }
    }
    public void RemoveCorrd(LinkedNode<Coordinate> NodeToRemove)
    {
        Coordinate CurrentCoord = NodeToRemove.data;

        CurrentCoord.decayed = true;

        NodeToRemove.data = CurrentCoord;
    }
    public int Length(LinkedList<Coordinate> MeasuringList)
    {
        int length = 0;

        LinkedNode<Coordinate> current = MeasuringList.head;

        while (current != null)
        {
            length++;

            current = current.next;
        }
        return length;
    }
    public T? ListIndexer(int indexNum)
    {
        LinkedNode<T> current = this.head;

        for (int i = 0; i < indexNum; i++)
        {
            current = current.next;
        }

        return current.data;
    }
    public void DisplayLL(LinkedList<Coordinate> DisplayList)
    {
        LinkedNode<Coordinate> CurrentNode = DisplayList.head;

        while (CurrentNode != null)
        {
            Console.WriteLine(CurrentNode.data.x + " " + CurrentNode.data.y);

            CurrentNode = CurrentNode.next;
        }
    }
}
public class LinkedQueue<T>
{
    private LinkedNode<T> Header;

    private LinkedNode<T> Footer;

    private int Count;

    public LinkedQueue()
    {
        Header = Footer = null;

        Count = 0;
    }
    public void Enqueue(T item)

    {
        LinkedNode<T> Current = new LinkedNode<T>(item);

        if (Footer == null)

        {
            Header = Current;

            Footer = Current;
        }
        else
        {
            Footer.next = Current;

            Footer = Current;
        }

        Count++;
    }
    public T Dequeue()
    {
        T value = Header.data;

        Header = Header.next;

        if (Header == null)

            Footer = null;

        Count--;

        return value;
    }
    public int count()
    {

        return Count;
    }
}
public struct Coordinate
{
    public int x;

    public int y;

    public int id;

    public bool decayed;

    public Coordinate(int xpass, int ypass, int idpass)

    {
        this.x = xpass;

        this.y = ypass;

        this.decayed = false;

        this.id = idpass;
    }
}
public class DecayParticle

{
    public bool absorbed;

    public float x;

    public float y;

    public string decayType;

    public float speedX;

    public float speedY;

    static Random random = new Random();

    public DecayParticle(float x, float y, string decayType)

    {
        absorbed = false;

        this.x = x;

        this.y = y;

        this.decayType = decayType;

        double angle = random.NextDouble() * 2 * Math.PI;

        float speed = 3;

        speedX = (float)(Math.Cos(angle) * speed);

        speedY = (float)(Math.Sin(angle) * speed);
    }
}
static class DecaySimulation
{
    static Gtk.DrawingArea drawingArea;

    static LinkedList<Coordinate> drawingAtoms;

    static bool drawingTimerRunning = false;

    static Random generator = new Random();

    static LinkedList<Coordinate> unDecayed;

    static LinkedList<Coordinate> allAtoms;

    static double decayConstant;

    static double deltaTime;

    static int AtomNumber;

    static LinkedList<DecayParticle> DecayedParticels = new LinkedList<DecayParticle>();

    static bool simulationRunning = false;

    public static void Decaysimulation(int passedAtomNumber, double passedDecayConstant, double passedDeltaTime, string passedDecayType)

    {
        int barrier1X = 1000;

        int barrier2X = 1100;

        int barrier3X = 1200;

        string decayType = passedDecayType;

        unDecayed = new LinkedList<Coordinate>();

        unDecayed = FillList(unDecayed, passedAtomNumber);

        allAtoms = new LinkedList<Coordinate>();

        LinkedNode<Coordinate> CurrentNode = unDecayed.head;

        while (CurrentNode != null)

        {
            allAtoms.Insert(CurrentNode.data);

            CurrentNode = CurrentNode.next;
        }

        if (simulationRunning || passedAtomNumber <= 0 || passedDeltaTime <= 0)

            return;
        AtomNumber = passedAtomNumber;

        decayConstant = passedDecayConstant;

        deltaTime = passedDeltaTime;

        simulationRunning = true;

        drawingAtoms = allAtoms;

        StartDrawing();

        GLib.Timeout.Add(1000, () => SimulationTick(decayType));

        GraphData = new LinkedList<GraphPoint>();

        Time = 0;

        StartingAtomNumber = passedAtomNumber;

        estimatedHalfLife = 0;

        GraphData.Insert(new GraphPoint(Time, AtomNumber));

        CalculateEstimatedHalfLife();

        Console.WriteLine("Elapsed time: " + Time);

        Console.WriteLine("Atoms remaining: " + AtomNumber);

        Console.WriteLine("Halfway point: " + (StartingAtomNumber / 2.0));

        CalculateEstimatedHalfLife();

        Console.WriteLine("Estimated half-life: " + estimatedHalfLife);

        if (graphDrawingArea != null)

            graphDrawingArea.QueueDraw();
    }
    static bool SimulationTick(string decayType)
    {

        Console.WriteLine("Number of undecayed atoms: " + AtomNumber);

        unDecayed.DisplayLL(unDecayed);

        unDecayed = RunMonteCarloRound(unDecayed, unDecayed.head, decayConstant, deltaTime, decayType);

        UpdateDrawingList(allAtoms, unDecayed);

        unDecayed = SweepList(unDecayed);

        AtomNumber = unDecayed.Length(unDecayed);

        Time += deltaTime;

        GraphData.Insert(new GraphPoint(Time, AtomNumber));

        if (graphDrawingArea != null)

            graphDrawingArea.QueueDraw();

        unDecayed.DisplayLL(unDecayed);

        CalculateEstimatedHalfLife();

        Console.WriteLine("time= " + Time);

        Console.WriteLine("Atoms remaining= " + AtomNumber);

        Console.WriteLine("Halfway point= " + (StartingAtomNumber / 2.0));

        CalculateEstimatedHalfLife();

        Console.WriteLine("Estimated half-life= " + estimatedHalfLife);

        if (graphDrawingArea != null)

            graphDrawingArea.QueueDraw();

        if (AtomNumber == 0)
        {

            simulationRunning = false;

            return false;
        }
        return true;
    }
    static LinkedList<Coordinate> RunMonteCarloRound(LinkedList<Coordinate> PassedDecayList, LinkedNode<Coordinate> currentNode, double decayConstant, double deltaTime, string decayType)
    {
        if (currentNode != null)
        {
            if (MonteCarloTestDecay(decayConstant, deltaTime))
            {
                BroadcastDecay(currentNode, decayType);

                PassedDecayList.RemoveCorrd(currentNode);
            }

            PassedDecayList = RunMonteCarloRound(PassedDecayList, currentNode.next, decayConstant, deltaTime, decayType);
        }

        return PassedDecayList;
    }
    static void UpdateDrawingList(LinkedList<Coordinate> allAtoms,LinkedList<Coordinate> unDecayed)
    {
        LinkedNode<Coordinate> CurrentNode = unDecayed.head;

        while (CurrentNode != null)
        {
            if (CurrentNode.data.decayed == true)
            {
                LinkedNode<Coordinate> DrawingNode = allAtoms.head;

                while (DrawingNode != null)
                {
                    if (DrawingNode.data.id == CurrentNode.data.id)

                    {
                        Coordinate CurrentCoord = DrawingNode.data;

                        CurrentCoord.decayed = true;

                        DrawingNode.data = CurrentCoord;
                    }
                    DrawingNode = DrawingNode.next;
                }
            }
            CurrentNode = CurrentNode.next;
        }
    }
    static void DrawBarriers(Cairo.Context cr)
    {
        cr.SetSourceRGB(0, 1, 0);

        cr.Rectangle(1000, 0, 5, 1000);

        cr.Rectangle(1100, 0, 5, 1000);

        cr.Rectangle(1200, 0, 5, 1000);

        cr.Fill();
    }
    static void BroadcastDecay(LinkedNode<Coordinate> CurrentNode, string decayType)
    {
        Coordinate CurrentCoord = CurrentNode.data;

        DecayParticle NewParticle = new DecayParticle(CurrentCoord.x * 15, CurrentCoord.y * 15, decayType);

        DecayedParticels.Insert(NewParticle);
    }
    public static void DrawDecay(Cairo.Context cr)
    {
        LinkedNode<DecayParticle> CurrentNode = DecayedParticels.head;

        while (CurrentNode != null)
        {
            DecayParticle CurrentParticle = CurrentNode.data;

            if (CurrentParticle.absorbed == false)
            {
                CurrentParticle.x += CurrentParticle.speedX;

                CurrentParticle.y += CurrentParticle.speedY;

                CheckBarrierCollision(CurrentParticle);

                if (CurrentParticle.absorbed == false)

                {
                    cr.SetSourceRGB(1, 1, 0);

                    cr.Rectangle(CurrentParticle.x, CurrentParticle.y, 4, 4);

                    cr.Fill();

                }
            }

            CurrentNode = CurrentNode.next;
        }
    }
    static bool MonteCarloTestDecay(double decayConstant, double ChangeInTime)
    {

        double decayProbability = 1 - Math.Exp(-decayConstant * ChangeInTime);

        double randomValue = generator.NextDouble();

        if (randomValue < decayProbability)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    public static LinkedList<Coordinate> FillList(LinkedList<Coordinate> FillingList, int AtomNumber)
    {
        if (AtomNumber <= 0)

            return FillingList;

        int width = 0;

        width = (int)Math.Ceiling(Math.Sqrt(AtomNumber));

        for (int i = 0; i < AtomNumber; i++)
        {
            Coordinate data = new Coordinate((i % width) + 1, (i / width) + 1, i);

            FillingList.Insert(data);
        }
        return FillingList;
    }
    static LinkedList<Coordinate> SweepList(LinkedList<Coordinate> ListToSweep)
    {
        LinkedQueue<Coordinate> SweepingQueue = new LinkedQueue<Coordinate>();

        LinkedNode<Coordinate> CurrentNode = ListToSweep.head;

        LinkedList<Coordinate> returnList = new LinkedList<Coordinate>();

        int lengthOfList = ListToSweep.Length(ListToSweep);

        int count = 0;

        while (count < lengthOfList)
        {
            if (IsEmpty(CurrentNode) == false)
            {
                SweepingQueue.Enqueue(CurrentNode.data);
            }

            CurrentNode = CurrentNode.next;

            count++;

            while (SweepingQueue.count() > 0)
            {
                returnList.Insert(SweepingQueue.Dequeue());
            }
        }
        return returnList;
    }
    public static bool IsEmpty(LinkedNode<Coordinate> testingNode)
    {
        if (testingNode.data.decayed == true)
        {
            return true;
        }

        return false;
    }
    public static void DrawingArea(Gtk.DrawingArea passedDrawingArea)
    {
        drawingArea = passedDrawingArea;

        drawingArea.Drawn += Draw;
    }
    static void Draw(object sender, Gtk.DrawnArgs args)
    {
        if (drawingAtoms != null)
        {
            DrawPartic(args.Cr, drawingAtoms);
        }
    }
    public static void StartDrawing()
    {
        if (drawingTimerRunning == true)

            return;

        drawingTimerRunning = true;

        GLib.Timeout.Add(16, DrawingTimer);

    }
    private static bool DrawingTimer()
    {
        if (drawingArea != null)

            drawingArea.QueueDraw();

        return true;
    }
    public static void GraphDrawingArea(Gtk.DrawingArea passedGraphArea)
    {
        graphDrawingArea = passedGraphArea;

        graphDrawingArea.Drawn += DrawGraph;
    }
    static void DrawGraph(object sender, Gtk.DrawnArgs args)
    {
        Cairo.Context DecayGraph = args.Cr;

        int width = graphDrawingArea.AllocatedWidth;

        int height = graphDrawingArea.AllocatedHeight;

        DecayGraph.SetSourceRGB(0, 0, 0);

        DecayGraph.Paint();

        DecayGraph.SetSourceRGB(0, 1, 1);

        DecayGraph.LineWidth = 2;

        double left = 50;

        double right = width - 20;

        double top = 20;

        double bottom = height - 35;

        DecayGraph.SetSourceRGB(1, 1, 1);

        DecayGraph.LineWidth = 1;

        DecayGraph.MoveTo(left, top);

        DecayGraph.LineTo(left, bottom);

        DecayGraph.LineTo(right, bottom);

        DecayGraph.Stroke();

        if (GraphData == null || GraphData.head == null)

            return;

        double maxTime = Time;

        if (maxTime <= 0)

            maxTime = 1;

        double maxAtoms = StartingAtomNumber;

        if (maxAtoms <= 0)

            maxAtoms = 1;

        LinkedNode<GraphPoint> CurrentNode = GraphData.head;

        bool firstPoint = true;

        DecayGraph.SetSourceRGB(0, 1, 1);

        DecayGraph.LineWidth = 2;

        while (CurrentNode != null)

        {
            GraphPoint point = CurrentNode.data;

            double x = left + (point.Time / maxTime) * (right - left);

            double y = bottom - ((double)point.Atoms / maxAtoms) * (bottom - top);

            if (firstPoint)

            {
                DecayGraph.MoveTo(x, y);

                firstPoint = false;

            }
            else
            {
                DecayGraph.LineTo(x, y);

            }
            CurrentNode = CurrentNode.next;

        }
        DecayGraph.SetSourceRGB(1, 1, 1);

        DecayGraph.SetFontSize(16);

        if (estimatedHalfLife > 0)

        {
            DecayGraph.MoveTo(left, height - 10);

            DecayGraph.ShowText("Estimated half-life: " + estimatedHalfLife.ToString("F2") + " years");

        }

        else

        {
            DecayGraph.MoveTo(left, height - 10);

            DecayGraph.ShowText("Estimated half-life: Calculating...");

        }
        DecayGraph.Stroke();

        DecayGraph.SetSourceRGB(1, 1, 1);

        DecayGraph.SetFontSize(14);

        DecayGraph.MoveTo(left, 15);

        DecayGraph.ShowText("Radioactive Decay");
    }
    public static void DrawPartic(Cairo.Context cr, LinkedList<Coordinate> unDecayed)

    {
        cr.SetSourceRGB(0, 0, 0);

        cr.Paint();

        LinkedNode<Coordinate> CurrentNode = unDecayed.head;

        while (CurrentNode != null)

        {
            Coordinate CurrentCoord = CurrentNode.data;

            if (CurrentCoord.decayed == true)

            {
                cr.SetSourceRGB(1, 0, 0);
            }
            else

            {
                cr.SetSourceRGB(0, 0, 1);
            }

            cr.Rectangle(CurrentCoord.x * 15, CurrentCoord.y * 15, 8, 8);

            cr.Fill();

            CurrentNode = CurrentNode.next;

        }

        cr.SetSourceRGB(0, 1, 0);

        cr.Rectangle(1000, 0, 5, 1000);

        cr.Fill();

        cr.SetSourceRGB(0, 1, 0);

        cr.Rectangle(1100, 0, 5, 1000);

        cr.Fill();

        cr.SetSourceRGB(0, 1, 0);

        cr.Rectangle(1200, 0, 5, 1000);

        cr.Fill();

        DecaySimulation.DrawBarriers(cr);

        DrawDecay(cr);

    }
    static LinkedList<GraphPoint> GraphData = new LinkedList<GraphPoint>();

    static double Time = 0;

    static int StartingAtomNumber;

    static double estimatedHalfLife = 0;

    static Gtk.DrawingArea graphDrawingArea;

    static void CalculateEstimatedHalfLife()

    {
        double halfAtoms = StartingAtomNumber / 2.0;

        LinkedNode<GraphPoint> CurrentNode = GraphData.head;

        while (CurrentNode != null && CurrentNode.next != null)

        {

            GraphPoint PreviousPoint = CurrentNode.data;

            GraphPoint NextPoint = CurrentNode.next.data;

            if (PreviousPoint.Atoms > halfAtoms && NextPoint.Atoms <= halfAtoms)

            {

                double fraction = (PreviousPoint.Atoms - halfAtoms) / (PreviousPoint.Atoms - NextPoint.Atoms);

                estimatedHalfLife = PreviousPoint.Time + fraction * (NextPoint.Time - PreviousPoint.Time);

                return;
            }

            CurrentNode = CurrentNode.next;
        }
    }
    static void CheckBarrierCollision(DecayParticle particle)
    {

        if (particle.absorbed)

            return;

        if (particle.x >= 1000)
        {

            if (particle.decayType == "Alpha")

                particle.absorbed = true;

        }
        if (particle.x >= 1100)

        {

            if (particle.decayType == "Alpha" || particle.decayType == "Beta")

                particle.absorbed = true;

        }

        if (particle.x >= 1200)

        {

            particle.absorbed = true;

        }
    }
}
public class GraphPoint
{
    public double Time;

    public int Atoms;
    public GraphPoint(double time, int atoms)
    {
        Time = time;

        Atoms = atoms;
    }
}
