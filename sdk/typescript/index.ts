export interface FrameColor {
    r: number; g: number; b: number; hex: string;
}

export interface ColorChangedParams {
    r: number; g: number; b: number; hex: string;
    secondary: FrameColor;
    brightness: number;
    effect: string;
    transition: number;
}

export interface DeviceInfo {
    name: string;
    type: string;
    typeCode: number;
    provider: string;
    leds: number;
}

type EventHandler = (data: any) => void;

class HardwareRuntimeClient {
    private ws: WebSocket | null = null;
    private url: string;
    private handlers: Map<string, EventHandler[]> = new Map();
    private messageId = 0;
    private pending: Map<number, { resolve: Function; reject: Function }> = new Map();

    constructor(port: number = 9245) {
        this.url = `ws://localhost:${port}`;
    }

    async connect(): Promise<void> {
        return new Promise((resolve, reject) => {
            this.ws = new WebSocket(this.url);
            this.ws.onopen = () => resolve();
            this.ws.onerror = () => reject(new Error('Connection failed'));
            this.ws.onmessage = (event) => this.handleMessage(event.data);
            this.ws.onclose = () => this.emit('disconnected', {});
        });
    }

    private handleMessage(data: string) {
        const msg = JSON.parse(data);
        if (msg.id !== undefined) {
            const pending = this.pending.get(msg.id);
            if (pending) { this.pending.delete(msg.id); msg.error ? pending.reject(msg.error) : pending.resolve(msg.result); }
        }
        if (msg.method) this.emit(msg.method, msg.params || {});
    }

    private async call(method: string, params?: any): Promise<any> {
        const id = ++this.messageId;
        return new Promise((resolve, reject) => {
            this.pending.set(id, { resolve, reject });
            this.ws?.send(JSON.stringify({ jsonrpc: '2.0', method, params, id }));
        });
    }

    on(event: string, handler: EventHandler): void {
        if (!this.handlers.has(event)) this.handlers.set(event, []);
        this.handlers.get(event)!.push(handler);
    }

    private emit(event: string, data: any): void {
        this.handlers.get(event)?.forEach(h => h(data));
    }

    async syncTheme(): Promise<void> {
        await this.connect();
        await this.call('subscribe');
        this.on('colorChanged', (p: ColorChangedParams) => {
            document.documentElement.style.setProperty('--hcr-primary', p.hex);
            document.documentElement.style.setProperty('--hcr-secondary', p.secondary.hex);
            document.documentElement.style.setProperty('--hcr-brightness', String(p.brightness));
            document.documentElement.style.setProperty('--hcr-effect', p.effect);
            this.emit('themeUpdated', {
                primary: p.hex,
                secondary: p.secondary.hex,
                brightness: p.brightness,
                effect: p.effect
            });
        });
    }

    onThemeUpdated(handler: (theme: { primary: string; secondary: string; brightness: number; effect: string }) => void): void {
        this.on('themeUpdated', handler);
    }

    async getColor(): Promise<FrameColor> { return this.call('getColor'); }
    async getEffect(): Promise<{ effect: string }> { return this.call('getEffect'); }
    async getDevices(): Promise<DeviceInfo[]> { return this.call('getDevices'); }
    async getCapabilities(): Promise<Record<string, any>> { return this.call('getCapabilities'); }
    async getQuality(): Promise<{ level: string; confidence: number; latencyMs: number }> { return this.call('getQuality'); }
    async getProvider(): Promise<{ name: string; version: string }> { return this.call('getProvider'); }
    async subscribe(): Promise<void> { await this.call('subscribe'); }

    onColorChanged(handler: (color: ColorChangedParams) => void): void { this.on('colorChanged', handler); }
    onEffectChanged(handler: (effect: { effect: string }) => void): void { this.on('effectChanged', handler); }

    disconnect(): void { this.ws?.close(); }
}

export { HardwareRuntimeClient };
