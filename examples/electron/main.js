const { app, BrowserWindow } = require('electron');

function createWindow() {
    const win = new BrowserWindow({
        width: 400,
        height: 520,
        resizable: false,
        title: 'Hardware Context - Electron',
        backgroundColor: '#1a1a2e',
        webPreferences: {
            nodeIntegration: false
        }
    });
    win.loadFile('index.html');
}

app.whenReady().then(createWindow);
app.on('window-all-closed', () => app.quit());
