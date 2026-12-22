type ClarityFunction = {
    (...args: unknown[]): void;
    q?: unknown[][];
};

declare global {
    interface Window {
        clarity?: ClarityFunction;
    }
}

const storageKey = 'analytics-consent';

const startClarity = (projectId: string) => {
    if (window.clarity) return;

    // Clarity replays the calls collected here once its script has arrived.
    const clarity: ClarityFunction = (...args) => { (clarity.q ??= []).push(args); };
    window.clarity = clarity;

    // Refusing the ad storage keeps Clarity from setting third-party cookies.
    clarity('consentv2', { ad_Storage: 'denied', analytics_Storage: 'granted' });

    const script = document.createElement('script');
    script.async = true;
    script.src = `https://www.clarity.ms/tag/${projectId}`;
    document.head.append(script);
};

// Returns null while the visitor has not made a choice yet.
export const initialize = (projectId: string) => {
    const consent = localStorage.getItem(storageKey);
    if (consent === 'granted') startClarity(projectId);
    return consent === 'granted' ? true : consent === 'denied' ? false : null;
};

export const setConsent = (projectId: string, allowed: boolean) => {
    localStorage.setItem(storageKey, allowed ? 'granted' : 'denied');

    if (allowed) {
        startClarity(projectId);
    }
    else if (window.clarity) {
        // This removes the cookies, but Clarity then goes on without them. Only a reload really stops it.
        window.clarity('consent', false);
        location.reload();
    }
};
