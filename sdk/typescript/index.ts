export interface RgbColor {
    r: number;
    g: number;
    b: number;
    hex: string;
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
            if (pending) {
                this.pending.delete(msg.id);
                if (msg.error) pending.reject(msg.error);
                else pending.resolve(msg.result);
            }
        }

        if (msg.method) {
            this.emit(msg.method, msg.params || {});
        }
    }

    private async call(method: string, params?: any): Promise<any> {
        const id = ++this.messageId;
        return new Promise((resolve, reject) => {
            this.pending.set(id, { resolve, reject });
            const msg = JSON.stringify({ jsonrpc: '2.0', method, params, id });
            this.ws?.send(msg);
        });
    }

    on(event: string, handler: EventHandler): void {
        if (!this.handlers.has(event)) this.handlers.set(event, []);
        this.handlers.get(event)!.push(handler);
    }

    private emit(event: string, data: any): void {
        const handlers = this.handlers.get(event);
        if (handlers) handlers.forEach(h => h(data));
    }

    async getColor(): Promise<RgbColor> { return this.call('getColor'); }
    async getEffect(): Promise<{ effect: string }> { return this.call('getEffect'); }
    async getDevices(): Promise<DeviceInfo[]> { return this.call('getDevices'); }
    async getCapabilities(): Promise<Record<string, any>> { return this.call('getCapabilities'); }
    async getQuality(): Promise<{ level: string; confidence: number; latencyMs: number }> { return this.call('getQuality'); }
    async getProvider(): Promise<{ name: string; version: string }> { return this.call('getProvider'); }
    async subscribe(): Promise<void> { await this.call('subscribe'); }

    onColorChanged(handler: (color: RgbColor) => void): void { this.on('colorChanged', handler); }
    onEffectChanged(handler: (effect: { effect: string }) => void): void { this.on('effectChanged', handler); }

    disconnect(): void { this.ws?.close(); }
}

export { HardwareRuntimeClient };
