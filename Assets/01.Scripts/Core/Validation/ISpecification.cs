// 값 하나가 규칙을 지키는지 묻고, 지키지 않을 때 보여 줄 안내문을 주는 명세.
public interface ISpecification<in T>
{
    string ErrorMessage { get; }

    bool IsSatisfiedBy(T candidate);
}
