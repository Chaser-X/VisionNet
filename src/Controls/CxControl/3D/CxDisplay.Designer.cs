using System;
using System.Windows.Forms;

namespace VisionNet.Controls
{
    public partial class CxDisplay
    {
        // ── Designer-generated UI component fields ───────────────────────────────
        private ContextMenuStrip       menu_right;
        private System.ComponentModel.IContainer components;
        private ToolStripMenuItem viewModeToolStripMenuItem;
        private ToolStripMenuItem surfaceModeToolStripMenuItem;
        private ToolStripMenuItem pointCloudToolStripMenuItem;
        private ToolStripMenuItem meshToolStripMenuItem;
        private ToolStripMenuItem orthographicToolStripMenuItem;
        private ToolStripMenuItem topToolStripMenuItem1;
        private ToolStripMenuItem frontToolStripMenuItem;
        private ToolStripMenuItem backToolStripMenuItem;
        private ToolStripMenuItem leftToolStripMenuItem;
        private ToolStripMenuItem rightToolStripMenuItem;
        private ToolStripMenuItem surfaceColorModeToolStripMenuItem;
        private ToolStripMenuItem colorMapToolStripMenuItem;
        private ToolStripMenuItem itensityToolStripMenuItem;
        private ToolStripMenuItem colorWithIntensityToolStripMenuItem;
        private ToolStripMenuItem diffToolStripMenuItem;
        private ToolStripMenuItem litToolStripMenuItem;
        private ToolStripMenuItem d2DToolStripMenuItem;

        // ── Dispose ──────────────────────────────────────────────────────────────

        private bool disposed = false;

        protected override void Dispose(bool disposing)
        {
            if (InvokeRequired) { Invoke(new Action(() => Dispose(disposing))); return; }

            if (!disposed)
            {
                if (disposing)
                {
                    // GL resource release is encapsulated in DisposeResources() (CxDisplay.cs).
                    DisposeResources();

                    components?.Dispose();
                    _hoverPickThrottle?.Stop();
                    _hoverPickThrottle?.Dispose();
                    _hoverPickThrottle = null;
                    _camera?.Dispose();
                    _coordinationItem?.Dispose();
                    _colorBarItem?.Dispose();
                    _coordTagItem?.Dispose();
                }
                disposed = true;
            }

            base.Dispose(disposing);
        }

        // ── InitializeComponent (designer-generated) ─────────────────────────────

        private void InitializeComponent()
        {
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.components = new System.ComponentModel.Container();
            this.menu_right = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.d2DToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.viewModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.orthographicToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.topToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.frontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.backToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.leftToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rightToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.surfaceModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pointCloudToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.meshToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.surfaceColorModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colorMapToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.itensityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.colorWithIntensityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.diffToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.litToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menu_right.SuspendLayout();
            this.SuspendLayout();

            this.menu_right.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menu_right.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.d2DToolStripMenuItem,
                this.viewModeToolStripMenuItem,
                this.surfaceModeToolStripMenuItem,
                this.surfaceColorModeToolStripMenuItem});
            this.menu_right.Name = "menu_right";
            this.menu_right.Size = new System.Drawing.Size(187, 92);

            this.d2DToolStripMenuItem.Name = "d2DToolStripMenuItem";
            this.d2DToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.d2DToolStripMenuItem.Text = "2D View";
            this.d2DToolStripMenuItem.Visible = false;
            this.d2DToolStripMenuItem.Click += new System.EventHandler(this.d2DToolStripMenuItem_Click);

            this.viewModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.orthographicToolStripMenuItem,
                this.topToolStripMenuItem1,
                this.frontToolStripMenuItem,
                this.backToolStripMenuItem,
                this.leftToolStripMenuItem,
                this.rightToolStripMenuItem});
            this.viewModeToolStripMenuItem.Name = "viewModeToolStripMenuItem";
            this.viewModeToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.viewModeToolStripMenuItem.Text = "ViewMode";

            this.orthographicToolStripMenuItem.Name = "orthographicToolStripMenuItem";
            this.orthographicToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.orthographicToolStripMenuItem.Text = "None";
            this.orthographicToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_ViewModeClick);

            this.topToolStripMenuItem1.Name = "topToolStripMenuItem1";
            this.topToolStripMenuItem1.Size = new System.Drawing.Size(108, 22);
            this.topToolStripMenuItem1.Text = "Top";
            this.topToolStripMenuItem1.Click += new System.EventHandler(this.toolStripMenuItem_ViewModeClick);

            this.frontToolStripMenuItem.Checked = true;
            this.frontToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.frontToolStripMenuItem.Name = "frontToolStripMenuItem";
            this.frontToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.frontToolStripMenuItem.Text = "Front";
            this.frontToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_ViewModeClick);

            this.backToolStripMenuItem.Name = "backToolStripMenuItem";
            this.backToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.backToolStripMenuItem.Text = "Back";
            this.backToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_ViewModeClick);

            this.leftToolStripMenuItem.Name = "leftToolStripMenuItem";
            this.leftToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.leftToolStripMenuItem.Text = "Left";
            this.leftToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_ViewModeClick);

            this.rightToolStripMenuItem.Name = "rightToolStripMenuItem";
            this.rightToolStripMenuItem.Size = new System.Drawing.Size(108, 22);
            this.rightToolStripMenuItem.Text = "Right";
            this.rightToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_ViewModeClick);

            this.surfaceModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.pointCloudToolStripMenuItem,
                this.meshToolStripMenuItem});
            this.surfaceModeToolStripMenuItem.Name = "surfaceModeToolStripMenuItem";
            this.surfaceModeToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.surfaceModeToolStripMenuItem.Text = "SurfaceMode";

            this.pointCloudToolStripMenuItem.Name = "pointCloudToolStripMenuItem";
            this.pointCloudToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.pointCloudToolStripMenuItem.Tag = "1";
            this.pointCloudToolStripMenuItem.Text = "PointCloud";
            this.pointCloudToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_SurfaceModeClick);

            this.meshToolStripMenuItem.Name = "meshToolStripMenuItem";
            this.meshToolStripMenuItem.Size = new System.Drawing.Size(139, 22);
            this.meshToolStripMenuItem.Tag = "2";
            this.meshToolStripMenuItem.Text = "Mesh";
            this.meshToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_SurfaceModeClick);

            this.surfaceColorModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.colorMapToolStripMenuItem,
                this.itensityToolStripMenuItem,
                this.colorWithIntensityToolStripMenuItem,
                this.diffToolStripMenuItem,
                this.litToolStripMenuItem});
            this.surfaceColorModeToolStripMenuItem.Name = "surfaceColorModeToolStripMenuItem";
            this.surfaceColorModeToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.surfaceColorModeToolStripMenuItem.Text = "SurfaceColorMode";

            this.colorMapToolStripMenuItem.Name = "colorMapToolStripMenuItem";
            this.colorMapToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.colorMapToolStripMenuItem.Text = "Color";
            this.colorMapToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_SurfaceColorModeClick);

            this.itensityToolStripMenuItem.Name = "itensityToolStripMenuItem";
            this.itensityToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.itensityToolStripMenuItem.Text = "Intensity";
            this.itensityToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_SurfaceColorModeClick);

            this.colorWithIntensityToolStripMenuItem.Name = "colorWithIntensityToolStripMenuItem";
            this.colorWithIntensityToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.colorWithIntensityToolStripMenuItem.Text = "ColorWithIntensity";
            this.colorWithIntensityToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_SurfaceColorModeClick);

            this.diffToolStripMenuItem.Name = "diffToolStripMenuItem";
            this.diffToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.diffToolStripMenuItem.Text = "Diff";
            this.diffToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_SurfaceColorModeClick);

            this.litToolStripMenuItem.Name = "litToolStripMenuItem";
            this.litToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
            this.litToolStripMenuItem.Text = "Lit";
            this.litToolStripMenuItem.Click += new System.EventHandler(this.toolStripMenuItem_SurfaceColorModeClick);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ContextMenuStrip = this.menu_right;
            // Redraw on demand only: CxDisplay invalidates explicitly (SafeInvalidate /
            // Invalidate) whenever data, camera, selection or overlays change. OpenTK's
            // GLControl repaints only when invalidated, so no timer trigger is involved.
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "CxDisplay";
            this.menu_right.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
