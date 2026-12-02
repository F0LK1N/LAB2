namespace Composite;

public class MainForm : Form
{
    private readonly Order _order = new("Заказ №1");
    private readonly TreeView _tree = new();
    private readonly TextBox _nameBox = new();
    private readonly NumericUpDown _priceBox = new()
    {
        Maximum = 1_000_000,
        DecimalPlaces = 0,
        Increment = 100
    };
    private readonly Label _totalLabel = new()
    {
        AutoSize = true,
        Font = new Font("Segoe UI", 12F, FontStyle.Bold)
    };

    public MainForm()
    {
        Text = "Лаба 2 — Composite: склад и заказы";
        ClientSize = new Size(860, 580);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;

        BuildDemoData();
        BuildUi();
        RefreshTree();
    }

    private void BuildDemoData()
    {
        var laptop = new Product("Ноутбук", 75_000m);
        var mouse = new Product("Мышь", 2_500m);
        var cable = new Product("Кабель HDMI", 700m);
        var charger = new Product("Зарядное устройство", 3_200m);

        var smallBox = new Box("Коробка с аксессуарами");
        smallBox.Add(mouse);
        smallBox.Add(cable);

        var bigBox = new Box("Коробка с техникой");
        bigBox.Add(laptop);
        bigBox.Add(smallBox);

        _order.Add(bigBox);
        _order.Add(charger);
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "Заказ содержит продукты и коробки, коробки — другие коробки и продукты. Цена считается рекурсивно.",
            Location = new Point(12, 12),
            Size = new Size(830, 24)
        };

        _tree.Location = new Point(12, 45);
        _tree.Size = new Size(500, 515);
        _tree.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
        _tree.HideSelection = false;

        var addGroup = new GroupBox
        {
            Text = "Добавить продукт",
            Location = new Point(530, 45),
            Size = new Size(318, 180)
        };

        var nameLabel = new Label { Text = "Название:", Location = new Point(12, 27), AutoSize = true };
        _nameBox.Location = new Point(12, 51);
        _nameBox.Size = new Size(290, 27);

        var priceLabel = new Label { Text = "Цена, ₽:", Location = new Point(12, 87), AutoSize = true };
        _priceBox.Location = new Point(90, 83);
        _priceBox.Size = new Size(150, 27);

        var addProductButton = new Button
        {
            Text = "Добавить в выбранную коробку",
            Location = new Point(12, 125),
            Size = new Size(290, 40)
        };
        addProductButton.Click += AddProduct_Click;

        addGroup.Controls.AddRange(new Control[] { nameLabel, _nameBox, priceLabel, _priceBox, addProductButton });

        var addBoxButton = new Button
        {
            Text = "Добавить пустую коробку",
            Location = new Point(530, 235),
            Size = new Size(318, 36)
        };
        addBoxButton.Click += AddBox_Click;

        var removeButton = new Button
        {
            Text = "Удалить выбранный элемент",
            Location = new Point(530, 279),
            Size = new Size(318, 36)
        };
        removeButton.Click += Remove_Click;

        _totalLabel.Location = new Point(530, 330);

        Controls.AddRange(new Control[]
        {
            title, _tree, addGroup, addBoxButton, removeButton, _totalLabel
        });
    }

    private void AddProduct_Click(object? sender, EventArgs e)
    {
        var name = _nameBox.Text.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show("Введите название продукта.", "Composite");
            return;
        }

        var target = GetTargetBox();
        var product = new Product(name, _priceBox.Value);
        target.Add(product);

        _nameBox.Clear();
        RefreshTree(target);
    }

    private void AddBox_Click(object? sender, EventArgs e)
    {
        var target = GetTargetBox();
        var number = target.Items.OfType<Box>().Count() + 1;
        var box = new Box($"Коробка {number}");
        target.Add(box);
        RefreshTree(box);
    }

    private void Remove_Click(object? sender, EventArgs e)
    {
        if (_tree.SelectedNode?.Tag is not IWarehouseItem item || ReferenceEquals(item, _order))
        {
            MessageBox.Show("Выберите продукт или коробку (но не сам заказ).", "Composite");
            return;
        }

        var parent = FindParent(_order, item);
        if (parent is null)
            return;

        parent.Remove(item);
        RefreshTree(parent);
    }

    private Box GetTargetBox()
    {
        var item = _tree.SelectedNode?.Tag as IWarehouseItem;
        return item switch
        {
            Box box => box,
            Product product => FindParent(_order, product) ?? _order,
            _ => _order
        };
    }

    private static Box? FindParent(Box parent, IWarehouseItem child)
    {
        if (parent.Items.Contains(child))
            return parent;

        foreach (var box in parent.Items.OfType<Box>())
        {
            var found = FindParent(box, child);
            if (found is not null)
                return found;
        }

        return null;
    }

    private void RefreshTree(IWarehouseItem? selectItem = null)
    {
        _tree.BeginUpdate();
        _tree.Nodes.Clear();

        var root = BuildNode(_order);
        _tree.Nodes.Add(root);
        root.ExpandAll();

        _tree.EndUpdate();

        _tree.SelectedNode = (selectItem is not null ? FindNode(root, selectItem) : null) ?? root;
        _totalLabel.Text = $"Итого по заказу: {_order.GetPrice():N0} ₽";
    }

    private static TreeNode BuildNode(IWarehouseItem item)
    {
        var text = item switch
        {
            Order order => $"{order.Name} — {order.GetPrice():N0} ₽",
            Box box => $"{box.Name} ({box.Items.Count} поз.) — {box.GetPrice():N0} ₽",
            Product product => $"{product.Name} — {product.Price:N0} ₽",
            _ => item.Name
        };

        var node = new TreeNode(text) { Tag = item };

        if (item is Box container)
        {
            foreach (var child in container.Items)
                node.Nodes.Add(BuildNode(child));
        }

        return node;
    }

    private static TreeNode? FindNode(TreeNode node, IWarehouseItem item)
    {
        if (ReferenceEquals(node.Tag, item))
            return node;

        foreach (TreeNode child in node.Nodes)
        {
            var found = FindNode(child, item);
            if (found is not null)
                return found;
        }

        return null;
    }
}
