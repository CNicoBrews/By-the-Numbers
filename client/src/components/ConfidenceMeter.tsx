interface ConfidenceMeterProps {
  score: number;
}

export default function ConfidenceMeter({ score }: ConfidenceMeterProps) {
  const clampedScore = Math.max(0, Math.min(100, score));

  let colorClass: string;
  let label: string;

  if (clampedScore < 40) {
    colorClass = 'confidence-low';
    label = 'Low';
  } else if (clampedScore <= 65) {
    colorClass = 'confidence-medium';
    label = 'Medium';
  } else {
    colorClass = 'confidence-high';
    label = 'High';
  }

  return (
    <div className="confidence-meter">
      <div className="confidence-header">
        <span className="confidence-label">Confidence</span>
        <span className={`confidence-value ${colorClass}`}>
          {clampedScore}%
          <span className="confidence-tag">{label}</span>
        </span>
      </div>
      <div className="confidence-track">
        <div
          className={`confidence-fill ${colorClass}`}
          style={{ width: `${clampedScore}%` }}
        />
      </div>
    </div>
  );
}
